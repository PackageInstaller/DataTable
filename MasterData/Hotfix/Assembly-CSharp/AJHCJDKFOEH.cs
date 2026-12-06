using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AJHCJDKFOEH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private ScrollListChild BPBNPJJHEKA;

	public AJHCJDKFOEH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void IBNBLAOFCEE()
	{
		BPBNPJJHEKA.PNIJEOPHBEE();
		foreach (uint item in IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.MPDDLCLCFPD())
		{
			GLAEOGBHDCN dataById = LKPKEOCIFAI.JOLCLIENINI.GetDataById(item);
			if (dataById != null && dataById.PAPJDGEPNMB == 1)
			{
				LuaBindingNew component = BPBNPJJHEKA.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
				Text text = component.GMBACJEEACH<Text>("mText_Title");
				Text text2 = component.GMBACJEEACH<Text>("mText_Hint");
				RectTransform aAKDAINNPBB = component.GMBACJEEACH<RectTransform>("mTrans_ImgDeco");
				text.text = dataById.JKHLOJHBMDD.EFBNCCHMFCE;
				string arg = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.FIOKPHBPJEI(dataById.MCECGOJNAPA);
				if (dataById.DADDFKBKHGG == 0)
				{
					text2.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(382094), arg);
				}
				else
				{
					text2.text = HOMJKCMHFCE.OEFJKLGKDEC((dataById.DADDFKBKHGG == 1) ? 382093 : 382094);
				}
				aAKDAINNPBB.KJKHOEOBEPE(dataById.DADDFKBKHGG == 0);
			}
		}
	}

	private void HBACGGGLJHI()
	{
		GDAFPBPJKPG.ABKMCKCGHPF(OBBAHOMKLNP);
		MKKIEBOAPAL.ABKMCKCGHPF(OBBAHOMKLNP);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		BPBNPJJHEKA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HBACGGGLJHI();
		IBNBLAOFCEE();
	}
}
