using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class KFCNEGEPMIK
{
	[CompilerGenerated]
	private sealed class HJLFJMPBDGG<T> where T : KNGJJKOEDGO
	{
		public KFCNEGEPMIK _003C_003E4__this;

		public object userData;

		internal void FAKFOGEDPJN()
		{
			_003C_003E4__this.FFFGAJGEOLP.OBOONDNMPED<T>(userData);
		}

		public HJLFJMPBDGG()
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
	}

	public readonly NPBEOIKACNH OEMBBCPEGBE;

	private global::KNKMJFCBJNF<KFCNEGEPMIK> FFFGAJGEOLP;

	private HashSet<uint> EIANMNCABEK = new HashSet<uint>();

	public KNGJJKOEDGO DGOJLAOEOJJ => (KNGJJKOEDGO)FFFGAJGEOLP.LNIBOOHEIAD;

	public void Update(float LPEDLCHNPJK, float AANEOANGHGB)
	{
		FFFGAJGEOLP?.Update(LPEDLCHNPJK, AANEOANGHGB);
	}

	public void POKNMPLHGLK(uint EBIKBKEKOHI)
	{
		if (!EIANMNCABEK.Contains(EBIKBKEKOHI))
		{
			Singleton<MessageSystemEx>.Instance.AddListener(EBIKBKEKOHI, EEKHCFIHBEP);
			EIANMNCABEK.Add(EBIKBKEKOHI);
		}
	}

	private void OBMNGKAELJJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (FFFGAJGEOLP == null)
		{
			return;
		}
		if (DGOJLAOEOJJ == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovCameraManager]当前状态机还没设置状态！");
			return;
		}
		DGOJLAOEOJJ.GetType();
		if (DGOJLAOEOJJ.CLOIGAPKOJL(IHIJNGMLPPK.PGLIFEADPLM, IHIJNGMLPPK.GPNEDNDNELJ, IHIJNGMLPPK))
		{
			DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableCameraLog);
		}
		else
		{
			DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableCameraLog);
		}
	}

	public void KDJGOAOGOLM()
	{
		FFFGAJGEOLP?.KDJGOAOGOLM();
		FFFGAJGEOLP = null;
		foreach (uint item in EIANMNCABEK)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(item, EEKHCFIHBEP);
		}
		EIANMNCABEK.Clear();
	}

	private void EEKHCFIHBEP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		OBMNGKAELJJ(IHIJNGMLPPK);
	}

	public void NIMAJCCANDJ(uint EBIKBKEKOHI)
	{
		if (EIANMNCABEK.Contains(EBIKBKEKOHI))
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(EBIKBKEKOHI, EEKHCFIHBEP);
			EIANMNCABEK.Remove(EBIKBKEKOHI);
		}
	}

	public void PHKGKIJGNIA<T>(object LCHDHKPOFMB = null, bool MAMDJECMAAF = true) where T : KNGJJKOEDGO
	{
		HJLFJMPBDGG<T> CS_0024_003C_003E8__locals7 = new HJLFJMPBDGG<T>();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.userData = LCHDHKPOFMB;
		KNGJJKOEDGO kNGJJKOEDGO = DGOJLAOEOJJ;
		if (kNGJJKOEDGO != null)
		{
			if (!(kNGJJKOEDGO is DNHIMAGHNJB dNHIMAGHNJB))
			{
				if (kNGJJKOEDGO is GIFLMGDMGBC)
				{
					FFFGAJGEOLP.OBOONDNMPED<T>(CS_0024_003C_003E8__locals7.userData);
				}
				return;
			}
			if (!MAMDJECMAAF)
			{
				FFFGAJGEOLP.OBOONDNMPED<T>(CS_0024_003C_003E8__locals7.userData);
				return;
			}
			DNHIMAGHNJB dNHIMAGHNJB2 = dNHIMAGHNJB;
			if (FFFGAJGEOLP.JJJALFFELEN<T>() != DGOJLAOEOJJ)
			{
				dNHIMAGHNJB2.HGALPMHFOJL(() =>
				{
					CS_0024_003C_003E8__locals7._003C_003E4__this.FFFGAJGEOLP.OBOONDNMPED<T>(CS_0024_003C_003E8__locals7.userData);
				});
			}
		}
		else
		{
			FFFGAJGEOLP.Start<T>(CS_0024_003C_003E8__locals7.userData);
		}
	}

	public KFCNEGEPMIK(NPBEOIKACNH EKKOCKECJEO, global::EGPLJDNJKAD<KFCNEGEPMIK> DPCPNOJGPBI, List<KNGJJKOEDGO> BJFADKFHDDO)
	{
		OEMBBCPEGBE = EKKOCKECJEO;
		global::LKIEDBJHDOG<KFCNEGEPMIK>[] bJFADKFHDDO = BJFADKFHDDO.ToArray();
		FFFGAJGEOLP = global::KNKMJFCBJNF<KFCNEGEPMIK>.CPHAJOBJLKL("DarKovCameraModel", this, DPCPNOJGPBI, bJFADKFHDDO);
	}
}
