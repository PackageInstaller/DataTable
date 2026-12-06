using System.Collections.Generic;
using Darkov.Common;
using Darkov.Runtime;
using UnityEngine;

public class IHICKINAPGK
{
	private void KBBJBLDOHKA(List<DarkovLevelConfigPartSO> EKMJMNDJLJF, List<DarkovInteractiveObjectRuntimeData> JNPKKNPHAOK)
	{
		if (EKMJMNDJLJF == null || JNPKKNPHAOK == null)
		{
			return;
		}
		HashSet<uint> iGIDHFGEENC = new HashSet<uint>();
		for (int i = 0; i < EKMJMNDJLJF.Count; i++)
		{
			DarkovLevelConfigPartSO darkovLevelConfigPartSO = EKMJMNDJLJF.get_Item(i);
			if (!(darkovLevelConfigPartSO == null))
			{
				DarkovInteractiveObjectConfig interactiveObjects = darkovLevelConfigPartSO.interactiveObjects;
				if (interactiveObjects != null)
				{
					LCMEOODIFBE(interactiveObjects.dynamicInstances, iGIDHFGEENC, JNPKKNPHAOK);
				}
			}
		}
	}

	private void LCMEOODIFBE(List<DarkovInteractiveObjectInstanceConfig> FJKAANNKHIK, HashSet<uint> IGIDHFGEENC, List<DarkovInteractiveObjectRuntimeData> AEHOBKJIEPP)
	{
		if (FJKAANNKHIK == null || FJKAANNKHIK.Count == 0)
		{
			return;
		}
		for (int i = 0; i < FJKAANNKHIK.Count; i++)
		{
			DarkovInteractiveObjectInstanceConfig darkovInteractiveObjectInstanceConfig = FJKAANNKHIK.get_Item(i);
			if (darkovInteractiveObjectInstanceConfig != null && (IGIDHFGEENC == null || darkovInteractiveObjectInstanceConfig.instanceId == 0 || !IGIDHFGEENC.Contains(darkovInteractiveObjectInstanceConfig.instanceId)) && FOAONKGEGFK(darkovInteractiveObjectInstanceConfig, out var DMLAAAJAFLL))
			{
				AEHOBKJIEPP.Add(DMLAAAJAFLL);
				if (IGIDHFGEENC != null && darkovInteractiveObjectInstanceConfig.instanceId != 0)
				{
					IGIDHFGEENC.Add(darkovInteractiveObjectInstanceConfig.instanceId);
				}
			}
		}
	}

	private string NEAGMDMJOAJ(DarkovLevelConfigPartSO BHKDNMIMMFI)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/<< 3)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ + /*Error near IL_000c: Stack underflow*/== 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0015: Stack underflow*/ <= (int)checked((sbyte)(long)/*Error near IL_0012: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0015: starg 147 (out-of-bounds)*/;
			if (/*Error near IL_0019: Stack underflow*/ <= /*Error near IL_0019: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0019: Invalid branch target*/;
		}
		if (/*Error near IL_0029: Stack underflow*/ < /*Error near IL_0029: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public List<DarkovInteractiveObjectRuntimeData> KJLGDIJNJHI(DarkovLevelConfigSO PKPGCBOJMMO)
	{
		List<DarkovInteractiveObjectRuntimeData> list = new List<DarkovInteractiveObjectRuntimeData>();
		if (PKPGCBOJMMO == null)
		{
			return list;
		}
		List<DarkovLevelConfigPartSO> list2 = FPBGAAEPLEI(PKPGCBOJMMO);
		if (list2.Count > 0)
		{
			KBBJBLDOHKA(list2, list);
		}
		return list;
	}

	public IHICKINAPGK()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private List<DarkovLevelConfigPartSO> FPBGAAEPLEI(DarkovLevelConfigSO PKPGCBOJMMO)
	{
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Invalid branch target*/;
	}

	private bool FOAONKGEGFK(DarkovInteractiveObjectInstanceConfig OHOBGIGFMNL, out DarkovInteractiveObjectRuntimeData DMLAAAJAFLL)
	{
		if (OHOBGIGFMNL == null)
		{
			DMLAAAJAFLL = null;
			return false;
		}
		if (OHOBGIGFMNL.instanceId == 0)
		{
			DMLAAAJAFLL = null;
			return false;
		}
		if (OHOBGIGFMNL.templateId == 0)
		{
			DMLAAAJAFLL = null;
			return false;
		}
		DMLAAAJAFLL = new DarkovInteractiveObjectRuntimeData();
		DMLAAAJAFLL.instanceId = OHOBGIGFMNL.instanceId;
		DMLAAAJAFLL.templateId = OHOBGIGFMNL.templateId;
		DMLAAAJAFLL.position = OHOBGIGFMNL.position;
		DMLAAAJAFLL.rotation = Quaternion.Euler(OHOBGIGFMNL.rotation);
		DMLAAAJAFLL.scale = OHOBGIGFMNL.scale;
		DMLAAAJAFLL.GGKJKFHHIEJ(OHOBGIGFMNL.paramOverrides);
		return true;
	}
}
