using System.Collections.Generic;
using CommonFrameWork;

public class HIDGlobalBindPage : HIDInputBindPageBase
{
	public InputHintConfig hintConfig;

	public HIDInputSystemConfig systemConfig;

	public BPJEGEMLOPH mode = BPJEGEMLOPH.SimulateSelectable;

	private Dictionary<NDLPBGGFIIO.HACJFDKDGEB, HIDInputActionBinding> IMEOOIFLODK;

	private Dictionary<NDLPBGGFIIO.HACJFDKDGEB, CLMNAFMCCFH> EJOEFJDADAC;

	private Dictionary<NDLPBGGFIIO.HACJFDKDGEB, HIDInputActionBinding> LIFJBMIOBKE;

	protected override MIIKKBHBBFB CBDENCBHFFL
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	private void NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB ILBHDFODPJI)
	{
		if (ILBHDFODPJI != NDLPBGGFIIO.HACJFDKDGEB.None)
		{
			HIDInputActionBinding hIDInputActionBinding = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
			hIDInputActionBinding.LPGHBBNLIFA(ILBHDFODPJI, this);
			hIDInputActionBinding.bindingAction = KOMKEFDIANP.Callback;
			hIDInputActionBinding.ActionTrigger = HMOFOADBDPM;
			IMEOOIFLODK.Add(ILBHDFODPJI, hIDInputActionBinding);
			LIFJBMIOBKE.Add(ILBHDFODPJI, hIDInputActionBinding);
		}
	}

	public void NLLIAIEHDGD()
	{
		foreach (KeyValuePair<NDLPBGGFIIO.HACJFDKDGEB, HIDInputActionBinding> item in LIFJBMIOBKE)
		{
			EAHFCLCHNPL.MGBABOEPEIH(item.Value);
		}
		LIFJBMIOBKE.Clear();
	}

	public override void LNAGMGODIAE(HIDInputActionBinding HGAAIBGFCBO, bool NJHOOKGFIDN, bool HFCJENMMGEM = false)
	{
		CLMNAFMCCFH value2;
		if (NJHOOKGFIDN)
		{
			if (EJOEFJDADAC.TryGetValue(HGAAIBGFCBO.PrimaryAction, out var value))
			{
				value.GHKHDLBECFP(HGAAIBGFCBO, HFCJENMMGEM);
				return;
			}
			EJOEFJDADAC.Add(HGAAIBGFCBO.PrimaryAction, new CLMNAFMCCFH(null, HGAAIBGFCBO.PrimaryAction));
			EJOEFJDADAC.get_Item(HGAAIBGFCBO.PrimaryAction).GHKHDLBECFP(HGAAIBGFCBO, HFCJENMMGEM);
		}
		else if (EJOEFJDADAC.TryGetValue(HGAAIBGFCBO.PrimaryAction, out value2))
		{
			value2.LBOOGIJFOGP(HGAAIBGFCBO);
		}
	}

	public bool LMEEHGNEBOG(HIDInputActionBinding PEGKPGKABMP)
	{
		if (EJOEFJDADAC.TryGetValue(PEGKPGKABMP.PrimaryAction, out var value))
		{
			return value.ADHAPMLDLIA(PEGKPGKABMP);
		}
		return false;
	}

	public override HIDInputActionBinding AFGJNKBKOBH(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		if (EJOEFJDADAC.TryGetValue(EKKHGACDHMG, out var value))
		{
			return value.AFGJNKBKOBH();
		}
		return null;
	}

	private void HMACEKGHIKA()
	{
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Triangle);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Square);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick_Up);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick_Down);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick_Left);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick_Right);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LT);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RT);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_L3);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_R3);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LB);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RB);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick_Up);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick_Down);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick_Left);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick_Right);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick_Horizontal);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick_Vertical);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick_Horizontal);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick_Vertical);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Down);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Up);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Left);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Right);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Touchpad);
		NHMHLJBGKEG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Options);
	}

	public override void LPGHBBNLIFA()
	{
		EJOEFJDADAC = new Dictionary<NDLPBGGFIIO.HACJFDKDGEB, CLMNAFMCCFH>();
		IMEOOIFLODK = new Dictionary<NDLPBGGFIIO.HACJFDKDGEB, HIDInputActionBinding>();
		LIFJBMIOBKE = new Dictionary<NDLPBGGFIIO.HACJFDKDGEB, HIDInputActionBinding>();
	}

	public override bool FKEGJICGHAG(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, HIDInputActionBinding HGAAIBGFCBO)
	{
		if (EJOEFJDADAC.TryGetValue(EKKHGACDHMG, out var value))
		{
			return value.FKEGJICGHAG(HGAAIBGFCBO);
		}
		return false;
	}

	public HIDInputActionBinding MCHBBPBCPNM(NDLPBGGFIIO.HACJFDKDGEB ILBHDFODPJI)
	{
		if (IMEOOIFLODK.TryGetValue(ILBHDFODPJI, out var value))
		{
			return value;
		}
		return null;
	}

	private void HMOFOADBDPM(HIDInputActionBinding PEGKPGKABMP)
	{
		if (Singleton<NNIJOGMCHKA>.Instance != null && Singleton<NNIJOGMCHKA>.Instance.BCJJHEABMHO != null)
		{
			Singleton<NNIJOGMCHKA>.Instance.BCJJHEABMHO.JNFMKNGDHFL(PEGKPGKABMP);
		}
	}

	public HIDInputActionBinding LNNOLBEDLFG(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		if (LIFJBMIOBKE.TryGetValue(EKKHGACDHMG, out var value))
		{
			return value;
		}
		return null;
	}

	public bool PGBMEDGPFCN()
	{
		if (hintConfig == null || systemConfig == null)
		{
			LPGHBBNLIFA();
			return true;
		}
		return false;
	}

	public Dictionary<NDLPBGGFIIO.HACJFDKDGEB, HIDInputActionBinding> NDNJELBLIAG()
	{
		return LIFJBMIOBKE;
	}

	private void IAICEFGPMIP()
	{
		Singleton<NNIJOGMCHKA>.Instance.EHPANKPBPDC();
	}

	public override bool MPLCALEGIII(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		return EJOEFJDADAC.ContainsKey(EKKHGACDHMG);
	}

	public void OHMLDNAMKAL(NDLPBGGFIIO.FGBGIFJMMGI FOMFAONJJPG)
	{
		HMACEKGHIKA();
	}

	public override LMEDFHMFHBJ KDDJIHFFPHF(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		if (EJOEFJDADAC.TryGetValue(EKKHGACDHMG, out var value))
		{
			return value.DFMMFMLGDAK();
		}
		return LMEDFHMFHBJ.None;
	}

	private void EPBFEFBKKEA()
	{
	}

	public override void BLFKPGPENDP()
	{
		mStatus = MPHHOBGBBKB.Hooked;
	}

	public override void BFACPAECAPA()
	{
		mStatus = MPHHOBGBBKB.UnHooked;
	}
}
