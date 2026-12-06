using UnityEngine;

namespace Darkov.Common;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class DarkovVolumeTriggerMarker : MonoBehaviour
{
	[Tooltip("所属关卡难度的触发器数据资产")]
	public DarkovVolumeTriggerSetSO set;

	[Tooltip("对应条目的映射键。资产内唯一,与 triggerId 无关,复制条目后不会重号")]
	public int editorUid;

	public DarkovVolumeTriggerGroup IGEJLEJJPMM()
	{
		if (set == null)
		{
			return null;
		}
		return set.HGLAGCKGEND(editorUid);
	}

	public void DNGOOEBKGBL(DarkovVolumeTriggerSetSO CDBHCJMHCEL, int FJLPDJOIEAI)
	{
		set = CDBHCJMHCEL;
		editorUid = FJLPDJOIEAI;
	}

	public DarkovVolumeTriggerConfig KPFNNJOPIPF()
	{
		if (set == null)
		{
			return null;
		}
		return set.NOJOCPAGOFB(editorUid);
	}

	public DarkovVolumeTriggerMarker()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
