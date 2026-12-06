using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class LIEFDMJFIAB
{
	[CompilerGenerated]
	private sealed class OFGIMGCAMBO<T> where T : DFKBMKJGBHE
	{
		public LIEFDMJFIAB _003C_003E4__this;

		public object userData;

		public OFGIMGCAMBO()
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

		internal void CNHFCDLCFLF()
		{
			_003C_003E4__this.FFFGAJGEOLP.OBOONDNMPED<T>(userData);
		}
	}

	public readonly KKDCJCLIKOK AIHHGGJACHM;

	private global::KNKMJFCBJNF<LIEFDMJFIAB> FFFGAJGEOLP;

	private readonly NBCHDAPBJLA GDOKHMHOCKH;

	private bool KJKLDAGMLKI;

	private HashSet<uint> LBHDHAOLKMK = new HashSet<uint>();

	protected readonly Dictionary<int, global::MKDDICDOMJM<DFKBMKJGBHE>> DJIAGNJADAL;

	public DFKBMKJGBHE DGOJLAOEOJJ => (DFKBMKJGBHE)FFFGAJGEOLP.LNIBOOHEIAD;

	public void POKNMPLHGLK(uint EBIKBKEKOHI)
	{
		if (!LBHDHAOLKMK.Contains(EBIKBKEKOHI))
		{
			Singleton<MessageSystemEx>.Instance.AddGlobalListener(EBIKBKEKOHI, EEKHCFIHBEP);
			LBHDHAOLKMK.Add(EBIKBKEKOHI);
		}
	}

	public void NIMAJCCANDJ(uint EBIKBKEKOHI)
	{
		if (LBHDHAOLKMK.Contains(EBIKBKEKOHI))
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(EBIKBKEKOHI, EEKHCFIHBEP);
			LBHDHAOLKMK.Remove(EBIKBKEKOHI);
		}
	}

	private void EEKHCFIHBEP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		OBMNGKAELJJ(IHIJNGMLPPK);
	}

	public void KDJGOAOGOLM()
	{
		FFFGAJGEOLP?.KDJGOAOGOLM();
		FFFGAJGEOLP = null;
		foreach (uint item in LBHDHAOLKMK)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(item, EEKHCFIHBEP);
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(1110014u, OLMIJIBHIHK);
		LBHDHAOLKMK.Clear();
	}

	public void Update(float LPEDLCHNPJK, float AANEOANGHGB)
	{
		FFFGAJGEOLP?.Update(LPEDLCHNPJK, AANEOANGHGB);
	}

	public void DMNAGNHAPLB<T>(object LCHDHKPOFMB = null, bool MAMDJECMAAF = true) where T : DFKBMKJGBHE
	{
		OFGIMGCAMBO<T> CS_0024_003C_003E8__locals7 = new OFGIMGCAMBO<T>();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.userData = LCHDHKPOFMB;
		DFKBMKJGBHE dFKBMKJGBHE = DGOJLAOEOJJ;
		if (dFKBMKJGBHE != null)
		{
			if (!(dFKBMKJGBHE is IHFCEBPEJHG iHFCEBPEJHG))
			{
				if (dFKBMKJGBHE is OCFOJOHFIGM)
				{
					FFFGAJGEOLP.OBOONDNMPED<T>(CS_0024_003C_003E8__locals7.userData);
				}
				return;
			}
			if (!MAMDJECMAAF)
			{
				FFFGAJGEOLP.OBOONDNMPED<T>(CS_0024_003C_003E8__locals7.userData);
				ICGIBJMKKJL.JDBICMFCDPD("change state {0}", DGOJLAOEOJJ.GDFKCANJPHO);
				return;
			}
			IHFCEBPEJHG iHFCEBPEJHG2 = iHFCEBPEJHG;
			if (FFFGAJGEOLP.JJJALFFELEN<T>() != DGOJLAOEOJJ)
			{
				iHFCEBPEJHG2.HGALPMHFOJL(() =>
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

	private void OLMIJIBHIHK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DGOJLAOEOJJ.OLMIJIBHIHK(DKMPBDOFJNA);
	}

	private void OBMNGKAELJJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (FFFGAJGEOLP == null)
		{
			return;
		}
		if (DGOJLAOEOJJ == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[DzCameraManager]当前状态机还没设置状态！");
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

	public LIEFDMJFIAB(NBCHDAPBJLA GDOKHMHOCKH, KKDCJCLIKOK AIHHGGJACHM, global::EGPLJDNJKAD<LIEFDMJFIAB> DPCPNOJGPBI, params DFKBMKJGBHE[] BJFADKFHDDO)
	{
		this.AIHHGGJACHM = AIHHGGJACHM;
		this.GDOKHMHOCKH = GDOKHMHOCKH;
		FFFGAJGEOLP = global::KNKMJFCBJNF<LIEFDMJFIAB>.CPHAJOBJLKL(GDOKHMHOCKH.ToString(), this, DPCPNOJGPBI, BJFADKFHDDO);
		Singleton<MessageSystemEx>.Instance.AddListener(1110014u, OLMIJIBHIHK);
	}
}
