////////////////////////////////////////////////////////////////////////////////////////
// This file is part of the U3 SDK: https://github.com/smartlydressedgames/u3-sdk/    //
// Please refer to the included LICENSE.txt for copyright notice and license details. //
////////////////////////////////////////////////////////////////////////////////////////
using System.Collections.Generic;

namespace SDG.Unturned
{
	public delegate void SelectedStorageItem(ItemJar jar);
	public delegate void GrabbedStorageItem(ItemJar jar);

	/// <summary>Flat storage view. Does not own page contents, scrolling, or transfers.</summary>
	public class SleekStorageItemList : SleekWrapper
	{
		public SelectedStorageItem onSelectedItem;
		public GrabbedStorageItem onGrabbedItem;
		private readonly List<SleekStorageItemRow> rows = new List<SleekStorageItemRow>();
		private bool _areRowsEnabled = true;

		public bool areRowsEnabled
		{
			get { ValidateNotDestroyed(); return _areRowsEnabled; }
			set
			{
				ValidateNotDestroyed();
				_areRowsEnabled = value;
				foreach (SleekStorageItemRow row in rows)
					row.setEnabled(value);
			}
		}

		public void addItem(ItemJar jar)
		{
			ValidateNotDestroyed();
			if (jar == null || indexOfJar(jar) >= 0)
				return;

			SleekStorageItemRow row = new SleekStorageItemRow(jar);
			row.onSelectedItem = onSelectedRow;
			row.onGrabbedItem = onGrabbedRow;
			row.setEnabled(_areRowsEnabled);
			rows.Add(row);
			AddChild(row);
			refreshLayout();
		}

		public void removeItem(ItemJar jar)
		{
			ValidateNotDestroyed();
			int index = indexOfJar(jar);
			if (index < 0)
				return;

			SleekStorageItemRow row = rows[index];
			rows.RemoveAt(index); // Preserve the order of the remaining rows.
			RemoveChild(row);
			refreshLayout();
		}

		public void updateItem(ItemJar jar)
		{
			ValidateNotDestroyed();
			int index = indexOfJar(jar);
			if (index < 0)
				return;

			rows[index].updateItem();
		}

		public void clear()
		{
			ValidateNotDestroyed();
			// Only remove owned rows. Inventory UI may attach its own click surface later.
			foreach (SleekStorageItemRow row in rows)
				RemoveChild(row);
			rows.Clear();
			SizeOffset_Y = 0;
		}

		public override void OnDestroy()
		{
			rows.Clear();
			onSelectedItem = null;
			onGrabbedItem = null;
		}

		private int indexOfJar(ItemJar jar)
		{
			for (int index = 0; index < rows.Count; ++index)
				if (object.ReferenceEquals(rows[index].jar, jar))
					return index;
			return -1;
		}

		private void refreshLayout()
		{
			for (int index = 0; index < rows.Count; ++index)
				rows[index].PositionOffset_Y = index * SleekStorageItemRow.Height;
			SizeOffset_Y = rows.Count * SleekStorageItemRow.Height;
		}

		private void onSelectedRow(ItemJar jar)
		{
			if (_areRowsEnabled)
				onSelectedItem?.Invoke(jar);
		}

		private void onGrabbedRow(ItemJar jar)
		{
			if (_areRowsEnabled)
				onGrabbedItem?.Invoke(jar);
		}

		public SleekStorageItemList() : base()
		{
			SizeScale_X = 1.0f;
		}
	}
}
