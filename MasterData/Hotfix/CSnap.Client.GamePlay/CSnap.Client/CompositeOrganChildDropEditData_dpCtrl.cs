using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class CompositeOrganChildDropEditData_dpCtrl : CompositeOrganChildDropEditData
{
	[Header("控制台序号（楼层），1开始")]
	public int dpCtrlIndex;
}
