using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class BEOAIOECANO : BEBJLKFCKDC
{
	private Action<LJGJDIOFICB> HNDJOHKFCDI;

	public Dictionary<LJGJDIOFICB, NIKIDMFCPIC> HGIHBCLMEKB;

	private LJGJDIOFICB OAEAACKGNOH;

	public LJGJDIOFICB IMPJIEAPCID => OAEAACKGNOH;

	private bool ABBLPPBPBHB()
	{
		List<ABODIJCIPCF> list = Singleton<AGGGDPHMFMI>.Instance.MGPFDIJGPCG();
		if (list == null)
		{
			return false;
		}
		foreach (ABODIJCIPCF item in list)
		{
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(item.BJHIGAPDGBP);
			if (dataById != null && dataById.BDOACHPHOKE == 0 && dataById.PAPJDGEPNMB == 9)
			{
				return true;
			}
		}
		return false;
	}

	private void BFMLDBBMELJ()
	{
		HGIHBCLMEKB = new Dictionary<LJGJDIOFICB, NIKIDMFCPIC>
		{
			{
				LJGJDIOFICB.LimitedActivity,
				new NIKIDMFCPIC
				{
					LOFOELMBDBM = 394096,
					ACNKMCJPLOI = LJGJDIOFICB.LimitedActivity,
					PCEGJIBDJFM = ABBLPPBPBHB
				}
			},
			{
				LJGJDIOFICB.OtherActivity,
				new NIKIDMFCPIC
				{
					LOFOELMBDBM = 394097,
					ACNKMCJPLOI = LJGJDIOFICB.OtherActivity,
					PCEGJIBDJFM = null
				}
			}
		};
	}

	public void BIAOPJMJOEO(Action<LJGJDIOFICB> PJOEPJLIBJB)
	{
		HNDJOHKFCDI = PJOEPJLIBJB;
	}

	public override void LPGHBBNLIFA(uint DONIJOKCEHD)
	{
	}

	public void GPCELFAFJFO(LJGJDIOFICB IEILGMKCPBD, Func<bool> PCEGJIBDJFM)
	{
		if (HGIHBCLMEKB.TryGetValue(IEILGMKCPBD, out var value))
		{
			value.PCEGJIBDJFM = PCEGJIBDJFM;
		}
	}

	public BEOAIOECANO(Transform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		BFMLDBBMELJ();
	}

	public bool FFCPKNEIDJI()
	{
		if (HGIHBCLMEKB.TryGetValue(OAEAACKGNOH, out var value))
		{
			return value.PCEGJIBDJFM?.Invoke() ?? true;
		}
		return true;
	}

	public void LPGHBBNLIFA(LJGJDIOFICB IEILGMKCPBD)
	{
		if (HGIHBCLMEKB.TryGetValue(IEILGMKCPBD, out var value))
		{
			OGMDGHNGGLD.text = HOMJKCMHFCE.OEFJKLGKDEC(value.LOFOELMBDBM);
		}
		OAEAACKGNOH = IEILGMKCPBD;
		if (IEILGMKCPBD == LJGJDIOFICB.OtherActivity)
		{
			UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, "Main/Activity/RegressTree/Hot");
			return;
		}
		UIRedPointWatcher.PHPOGLMNDIG(HDNOCBKKKCH);
		HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	protected override void MMCAMNHHCKN(GameObject BPNAMLNEDMJ)
	{
		HNDJOHKFCDI?.Invoke(OAEAACKGNOH);
	}
}
