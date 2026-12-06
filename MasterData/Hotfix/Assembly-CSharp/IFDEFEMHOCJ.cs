using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class IFDEFEMHOCJ
{
	private Dictionary<KeyCode, ABMFGNDBCDL> BKEJBAPMHPD = new Dictionary<KeyCode, ABMFGNDBCDL>();

	private Dictionary<ABMFGNDBCDL, KeyCode> AKNPJKJKPKE = new Dictionary<ABMFGNDBCDL, KeyCode>();

	private Dictionary<KeyCode, bool> NGEGJKBEEJO = new Dictionary<KeyCode, bool>();

	public Dictionary<OBNOPBOOFPD, List<KeyCode>> CGBLNOEKJNG = new Dictionary<OBNOPBOOFPD, List<KeyCode>>();

	public Dictionary<OBNOPBOOFPD, bool> CCLKFCLPECG = new Dictionary<OBNOPBOOFPD, bool>();

	private bool DAKJCDAONKI;

	private bool LIELHDMJDND = true;

	private bool ICMMLCOCPFC;

	public bool LENNFEDODFI(OBNOPBOOFPD BPGHOEOFOFD)
	{
		if (!LLLHNNKPJAC())
		{
			return false;
		}
		if (BKFLHOJEIKM())
		{
			return false;
		}
		if (CCLKFCLPECG.ContainsKey(BPGHOEOFOFD))
		{
			return CCLKFCLPECG.get_Item(BPGHOEOFOFD);
		}
		return true;
	}

	public void KCGMLGIPGJJ(OBNOPBOOFPD BPGHOEOFOFD, bool IMBDBDFDNLH)
	{
		if (CGBLNOEKJNG.TryGetValue(BPGHOEOFOFD, out var value))
		{
			foreach (KeyCode item in value)
			{
				if (NGEGJKBEEJO.ContainsKey(item))
				{
					NGEGJKBEEJO.set_Item(item, IMBDBDFDNLH);
				}
			}
		}
		if (CCLKFCLPECG.ContainsKey(BPGHOEOFOFD))
		{
			CCLKFCLPECG.set_Item(BPGHOEOFOFD, IMBDBDFDNLH);
		}
	}

	public bool BKFLHOJEIKM()
	{
		return ICMMLCOCPFC;
	}

	public void LPGHBBNLIFA()
	{
		GGMBBFPLMHH();
		LLLHNNKPJAC();
		List<KeyCode> list = new List<KeyCode>(6);
		list.Add(KeyCode.Escape);
		list.Add(KeyCode.R);
		list.Add(KeyCode.T);
		list.Add(KeyCode.O);
		list.Add(KeyCode.Equals);
		list.Add(KeyCode.Z);
		CGBLNOEKJNG.Add(OBNOPBOOFPD.Button, list);
		CCLKFCLPECG.Add(OBNOPBOOFPD.Button, value: true);
		MHAHJPICLNG(KeyCode.Escape, ABMFGNDBCDL.SettingBtn);
		MHAHJPICLNG(KeyCode.R, ABMFGNDBCDL.TurnBackBtn);
		MHAHJPICLNG(KeyCode.T, ABMFGNDBCDL.RoundOverBtn);
		MHAHJPICLNG(KeyCode.O, ABMFGNDBCDL.AutoCombatBtn);
		MHAHJPICLNG(KeyCode.Equals, ABMFGNDBCDL.Default);
		MHAHJPICLNG(KeyCode.Z, ABMFGNDBCDL.StandByBtn);
		List<KeyCode> list2 = new List<KeyCode>();
		list2.Add(KeyCode.Z);
		CGBLNOEKJNG.Add(OBNOPBOOFPD.StandBy, list2);
		CCLKFCLPECG.Add(OBNOPBOOFPD.StandBy, value: true);
		MHAHJPICLNG(KeyCode.Z, ABMFGNDBCDL.StandByBtn);
		List<KeyCode> list3 = new List<KeyCode>(8);
		list3.Add(KeyCode.Alpha1);
		list3.Add(KeyCode.Alpha2);
		list3.Add(KeyCode.Alpha3);
		list3.Add(KeyCode.Alpha4);
		list3.Add(KeyCode.Alpha5);
		list3.Add(KeyCode.Alpha6);
		CGBLNOEKJNG.Add(OBNOPBOOFPD.ReleaseSkill, list3);
		CCLKFCLPECG.Add(OBNOPBOOFPD.ReleaseSkill, value: true);
		MHAHJPICLNG(KeyCode.Alpha1, ABMFGNDBCDL.Default);
		MHAHJPICLNG(KeyCode.Alpha2, ABMFGNDBCDL.Default);
		MHAHJPICLNG(KeyCode.Alpha3, ABMFGNDBCDL.Default);
		MHAHJPICLNG(KeyCode.Alpha4, ABMFGNDBCDL.Default);
		MHAHJPICLNG(KeyCode.Alpha5, ABMFGNDBCDL.Default);
		MHAHJPICLNG(KeyCode.Alpha6, ABMFGNDBCDL.Default);
		List<KeyCode> list4 = new List<KeyCode>();
		list4.Add(KeyCode.Mouse1);
		list4.Add(KeyCode.Space);
		list4.Add(KeyCode.Escape);
		list4.Add(KeyCode.Z);
		CGBLNOEKJNG.Add(OBNOPBOOFPD.ConfirmAndCancel, list4);
		CCLKFCLPECG.Add(OBNOPBOOFPD.ConfirmAndCancel, value: true);
		MHAHJPICLNG(KeyCode.Mouse1, ABMFGNDBCDL.Default);
		MHAHJPICLNG(KeyCode.Space, ABMFGNDBCDL.Default);
		List<KeyCode> list5 = new List<KeyCode>();
		list5.Add(KeyCode.F);
		CGBLNOEKJNG.Add(OBNOPBOOFPD.Interative, list5);
		CCLKFCLPECG.Add(OBNOPBOOFPD.Interative, value: true);
		MHAHJPICLNG(KeyCode.F, ABMFGNDBCDL.Default);
		List<KeyCode> list6 = new List<KeyCode>();
		list6.Add(KeyCode.C);
		CGBLNOEKJNG.Add(OBNOPBOOFPD.DetailPanel, list6);
		CCLKFCLPECG.Add(OBNOPBOOFPD.DetailPanel, value: true);
		MHAHJPICLNG(KeyCode.C, ABMFGNDBCDL.Default);
		List<KeyCode> list7 = new List<KeyCode>();
		list7.Add(KeyCode.Tab);
		list7.Add(KeyCode.LeftShift);
		list7.Add(KeyCode.Y);
		CGBLNOEKJNG.Add(OBNOPBOOFPD.RoleChange, list7);
		CCLKFCLPECG.Add(OBNOPBOOFPD.RoleChange, value: true);
		MHAHJPICLNG(KeyCode.Tab, ABMFGNDBCDL.Default);
		MHAHJPICLNG(KeyCode.LeftShift, ABMFGNDBCDL.Default);
		MHAHJPICLNG(KeyCode.Y, ABMFGNDBCDL.Default);
		List<KeyCode> list8 = new List<KeyCode>();
		list8.Add(KeyCode.Q);
		list8.Add(KeyCode.E);
		CGBLNOEKJNG.Add(OBNOPBOOFPD.Camera, list8);
		CCLKFCLPECG.Add(OBNOPBOOFPD.Camera, value: true);
		MHAHJPICLNG(KeyCode.Q, ABMFGNDBCDL.Default);
		MHAHJPICLNG(KeyCode.E, ABMFGNDBCDL.Default);
	}

	private void GGMBBFPLMHH()
	{
		CGBLNOEKJNG.Clear();
		CCLKFCLPECG.Clear();
		BKEJBAPMHPD.Clear();
		AKNPJKJKPKE.Clear();
		NGEGJKBEEJO.Clear();
		DAKJCDAONKI = false;
		LIELHDMJDND = true;
		ICMMLCOCPFC = false;
	}

	public bool LLLHNNKPJAC()
	{
		HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
		if (hNOIJIAPLAD != null && !DAKJCDAONKI)
		{
			DAKJCDAONKI = true;
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(hNOIJIAPLAD.BJHIGAPDGBP, NOFFPLPFIDD: false);
			bool flag = oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0;
			LIELHDMJDND = !hNOIJIAPLAD.IBNFNEBOHML || (hNOIJIAPLAD.IBNFNEBOHML && !flag);
		}
		return LIELHDMJDND;
	}

	public bool JBHKDOJDIPJ(ABMFGNDBCDL DCAABPAJIIN)
	{
		if (AKNPJKJKPKE.TryGetValue(DCAABPAJIIN, out var value))
		{
			return KLLDNJCCDNL(value);
		}
		return true;
	}

	public void NIJCKENBIHJ()
	{
		GGMBBFPLMHH();
	}

	public void ONAFDMHFMJE(KeyCode ENOPGNALLNL, bool IMBDBDFDNLH)
	{
		if (NGEGJKBEEJO.ContainsKey(ENOPGNALLNL))
		{
			NGEGJKBEEJO.set_Item(ENOPGNALLNL, IMBDBDFDNLH);
		}
	}

	public void MAAJHBOBOGI(bool IMBDBDFDNLH)
	{
		ICMMLCOCPFC = IMBDBDFDNLH;
	}

	public void JDOMLDHEKDN(bool DCNCKLOKFJM)
	{
		foreach (KeyValuePair<OBNOPBOOFPD, List<KeyCode>> item in CGBLNOEKJNG)
		{
			foreach (KeyCode item2 in item.Value)
			{
				if (NGEGJKBEEJO.ContainsKey(item2))
				{
					NGEGJKBEEJO.set_Item(item2, DCNCKLOKFJM);
				}
			}
		}
	}

	public void MHAHJPICLNG(KeyCode ENOPGNALLNL, ABMFGNDBCDL LGKOCHOHCHC)
	{
		if (LGKOCHOHCHC != ABMFGNDBCDL.Default)
		{
			if (!BKEJBAPMHPD.ContainsKey(ENOPGNALLNL))
			{
				BKEJBAPMHPD.Add(ENOPGNALLNL, LGKOCHOHCHC);
			}
			if (!AKNPJKJKPKE.ContainsKey(LGKOCHOHCHC))
			{
				AKNPJKJKPKE.Add(LGKOCHOHCHC, ENOPGNALLNL);
			}
		}
		if (!NGEGJKBEEJO.ContainsKey(ENOPGNALLNL))
		{
			NGEGJKBEEJO.Add(ENOPGNALLNL, value: true);
		}
	}

	public bool KLLDNJCCDNL(KeyCode ENOPGNALLNL)
	{
		if (!LLLHNNKPJAC())
		{
			return false;
		}
		if (BKFLHOJEIKM())
		{
			return false;
		}
		if (NGEGJKBEEJO.ContainsKey(ENOPGNALLNL))
		{
			return NGEGJKBEEJO.get_Item(ENOPGNALLNL);
		}
		return true;
	}
}
