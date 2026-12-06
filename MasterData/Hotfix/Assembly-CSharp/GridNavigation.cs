using System;
using System.Collections.Generic;

[Serializable]
public struct GridNavigation
{
	public NavigableGridBase upGrid;

	public NavigableGridBase downGrid;

	public NavigableGridBase leftGrid;

	public NavigableGridBase rightGrid;

	public List<NavigableGridBase> coUpGrid;

	public List<NavigableGridBase> coDownGrid;

	public List<NavigableGridBase> coLeftGrid;

	public List<NavigableGridBase> coRightGrid;

	public NavigableGridBase OPBAFLIGHLF(int JINOKPDFADM, int HIHDCPBDGDB, PGGMKELCIFE LDGMPMNJILM = null)
	{
		if (JINOKPDFADM < 0)
		{
			if (leftGrid != null && leftGrid.NABPOBPJCIO())
			{
				if (LDGMPMNJILM == null)
				{
					return leftGrid;
				}
				if (LDGMPMNJILM(leftGrid))
				{
					return leftGrid;
				}
			}
			if (coLeftGrid != null && coLeftGrid.Count > 0)
			{
				foreach (NavigableGridBase item in coLeftGrid)
				{
					if (item != null && item.NABPOBPJCIO())
					{
						if (LDGMPMNJILM == null)
						{
							return item;
						}
						if (LDGMPMNJILM(item))
						{
							return item;
						}
					}
				}
			}
		}
		if (JINOKPDFADM > 0)
		{
			if (rightGrid != null && rightGrid.NABPOBPJCIO())
			{
				if (LDGMPMNJILM == null)
				{
					return rightGrid;
				}
				if (LDGMPMNJILM(rightGrid))
				{
					return rightGrid;
				}
			}
			if (coRightGrid != null && coRightGrid.Count > 0)
			{
				foreach (NavigableGridBase item2 in coRightGrid)
				{
					if (item2 != null && item2.NABPOBPJCIO())
					{
						if (LDGMPMNJILM == null)
						{
							return item2;
						}
						if (LDGMPMNJILM(item2))
						{
							return item2;
						}
					}
				}
			}
		}
		if (HIHDCPBDGDB < 0)
		{
			if (upGrid != null && upGrid.NABPOBPJCIO())
			{
				if (LDGMPMNJILM == null)
				{
					return upGrid;
				}
				if (LDGMPMNJILM(upGrid))
				{
					return upGrid;
				}
			}
			if (coUpGrid != null && coUpGrid.Count > 0)
			{
				foreach (NavigableGridBase item3 in coUpGrid)
				{
					if (item3 != null && item3.NABPOBPJCIO())
					{
						if (LDGMPMNJILM == null)
						{
							return item3;
						}
						if (LDGMPMNJILM(item3))
						{
							return item3;
						}
					}
				}
			}
		}
		if (HIHDCPBDGDB > 0)
		{
			if (downGrid != null && downGrid.NABPOBPJCIO())
			{
				if (LDGMPMNJILM == null)
				{
					return downGrid;
				}
				if (LDGMPMNJILM(downGrid))
				{
					return downGrid;
				}
			}
			if (coDownGrid != null && coDownGrid.Count > 0)
			{
				foreach (NavigableGridBase item4 in coDownGrid)
				{
					if (item4 != null && item4.NABPOBPJCIO())
					{
						if (LDGMPMNJILM == null)
						{
							return item4;
						}
						if (LDGMPMNJILM(item4))
						{
							return item4;
						}
					}
				}
			}
		}
		return null;
	}
}
