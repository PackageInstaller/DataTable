using System.Collections.Generic;
using UnityEngine;

namespace GF2.Cutscene;

public class CutsceneTimelineNestLodLoader : MonoBehaviour
{
	[Header("皮肤ID")]
	[SerializeField]
	private uint m_ClothId;

	[SerializeField]
	[Header("部件ID")]
	private ClothPartsDefine m_ClothPartsDefine;

	[SerializeField]
	[Header("是否是整备室模型")]
	private bool m_DormGun;

	public CutsceneTimelineNestLodLoader()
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

	public void GLGDGONNDCH()
	{
		LODCustomGroup component = GetComponent<LODCustomGroup>();
		component.FMIGCLBEFLP(0, BOGLNCMNGGG: false);
		component.FOILKELLMPC(0);
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		foreach (ClothPartElement clothPartElement in m_ClothPartsDefine.ClothPartElements)
		{
			dictionary.IOBENOIMPFL(clothPartElement.PartGroupId, clothPartElement.PartId);
		}
		DPAAPGDMIKK bLBAOLKJKLI = DPAAPGDMIKK.IJCJHOBGOLM(m_ClothId, dictionary.HFIOGCOCBPK(m_ClothId), m_DormGun ? ReplaceableModel.NCAMMDGGFNF.Dorm : ReplaceableModel.NCAMMDGGFNF.Fight);
		OCPKOJOMJJE.AABFLHBICFC(gameObject, component.FMCPIGLPNFB(), bLBAOLKJKLI);
	}
}
