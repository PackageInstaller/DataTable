using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public abstract class NDJHGLCBJBB
{
	[CompilerGenerated]
	private sealed class DAIBNEEEKEI
	{
		public GBFLNANHCNI trigger;

		internal void IIDJFPAGKLD(HIDInputActionBinding ctx)
		{
			trigger?.Invoke(ctx.PrimaryAction, ctx.UserData);
		}

		public DAIBNEEEKEI()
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

	[CompilerGenerated]
	private sealed class IELMHNOJLJD
	{
		public GBFLNANHCNI trigger;

		public IELMHNOJLJD()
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

		internal void HGIBKIOGGKL(HIDInputActionBinding ctx)
		{
			trigger?.Invoke(ctx.PrimaryAction, ctx.UserData);
		}
	}

	[CompilerGenerated]
	private sealed class ILGBGAGDMAJ
	{
		public GBFLNANHCNI mTrigger;

		internal void HGIBKIOGGKL(HIDInputActionBinding ctx)
		{
			mTrigger?.Invoke(ctx.PrimaryAction, ctx.UserData);
		}

		public ILGBGAGDMAJ()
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

	protected Dictionary<NDLPBGGFIIO.HACJFDKDGEB, HIDInputActionBinding> DBNHKJJAILO = new Dictionary<NDLPBGGFIIO.HACJFDKDGEB, HIDInputActionBinding>();

	private bool ABIEODDLDPI;

	private bool CDDJKLOJGNF;

	public bool DDBHCCPPLAG => ABIEODDLDPI;

	public void GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB CJDMLLCOCGH, GBFLNANHCNI MGECHKNIMJO = null, object LCHDHKPOFMB = null, PPMBNIEFEDN MLIFPOFBLAD = PPMBNIEFEDN.None, int KFHKDLHKMLC = 0)
	{
		IELMHNOJLJD CS_0024_003C_003E8__locals2 = new IELMHNOJLJD();
		CS_0024_003C_003E8__locals2.trigger = MGECHKNIMJO;
		if (DBNHKJJAILO.TryGetValue(CJDMLLCOCGH, out var _))
		{
			Debug.LogError(CJDMLLCOCGH.ToString() + "已存在，不要重复绑定");
			return;
		}
		HIDInputActionBinding hIDInputActionBinding = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
		hIDInputActionBinding.LPGHBBNLIFA(CJDMLLCOCGH, this, MLIFPOFBLAD, KFHKDLHKMLC, LCHDHKPOFMB);
		hIDInputActionBinding.DGNCKMMEILA((HIDInputActionBinding ctx) =>
		{
			CS_0024_003C_003E8__locals2.trigger?.Invoke(ctx.PrimaryAction, ctx.UserData);
		});
		hIDInputActionBinding.BindVisible = true;
		DBNHKJJAILO.Add(CJDMLLCOCGH, hIDInputActionBinding);
		if (ABIEODDLDPI)
		{
			Singleton<NNIJOGMCHKA>.Instance.KNLDKFCMJKJ(hIDInputActionBinding);
		}
	}

	public bool GFFMONCPDHF()
	{
		return CDDJKLOJGNF;
	}

	public virtual void HJKOMFCNEKL()
	{
		List<NDLPBGGFIIO.HACJFDKDGEB> list = global::CBJBMMNFNCJ<List<NDLPBGGFIIO.HACJFDKDGEB>>.BPNNBLKPKGL();
		list.AddRange(DBNHKJJAILO.Keys);
		foreach (NDLPBGGFIIO.HACJFDKDGEB item in list)
		{
			CHODNIJENFO(item);
		}
		global::CBJBMMNFNCJ<List<NDLPBGGFIIO.HACJFDKDGEB>>.ReleaseGlobal(list);
	}

	protected virtual void OnUpdate()
	{
	}

	public void OKLKJLAPMGP()
	{
		if (ABIEODDLDPI)
		{
			OnUpdate();
		}
	}

	public virtual void CHODNIJENFO(NDLPBGGFIIO.HACJFDKDGEB CJDMLLCOCGH)
	{
		if (DBNHKJJAILO.TryGetValue(CJDMLLCOCGH, out var value))
		{
			if (ABIEODDLDPI)
			{
				Singleton<NNIJOGMCHKA>.Instance.IGLANPBGNKJ(value);
			}
			GFPSHintContainer hintContainer;
			if (value.uiComp is GFPSHintContainer gFPSHintContainer)
			{
				gFPSHintContainer.FMLKAINNBHO(value);
			}
			else if ((object)(hintContainer = value.hintContainer) != null)
			{
				hintContainer.FMLKAINNBHO(value);
			}
			DBNHKJJAILO.Remove(CJDMLLCOCGH);
			EAHFCLCHNPL.MGBABOEPEIH(value);
		}
	}

	public abstract void Init();

	public virtual void FKBEHNIDJED()
	{
		ILLIIPANEOH();
		foreach (KeyValuePair<NDLPBGGFIIO.HACJFDKDGEB, HIDInputActionBinding> item in DBNHKJJAILO)
		{
			EAHFCLCHNPL.MGBABOEPEIH(item.Value);
		}
		DBNHKJJAILO.Clear();
	}

	public void GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB CJDMLLCOCGH, GFPSHintContainer MLIFPOFBLAD = null, GBFLNANHCNI BHDKACPBIKJ = null, object LCHDHKPOFMB = null, int KFHKDLHKMLC = 0)
	{
		ILGBGAGDMAJ CS_0024_003C_003E8__locals2 = new ILGBGAGDMAJ();
		CS_0024_003C_003E8__locals2.mTrigger = BHDKACPBIKJ;
		if (DBNHKJJAILO.TryGetValue(CJDMLLCOCGH, out var _))
		{
			Debug.LogError(CJDMLLCOCGH.ToString() + "已存在，不要重复绑定");
			return;
		}
		HIDInputActionBinding hIDInputActionBinding = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
		hIDInputActionBinding.hintContainer = MLIFPOFBLAD;
		hIDInputActionBinding.LPGHBBNLIFA(CJDMLLCOCGH, this, PPMBNIEFEDN.None, KFHKDLHKMLC, LCHDHKPOFMB);
		hIDInputActionBinding.DGNCKMMEILA((HIDInputActionBinding ctx) =>
		{
			CS_0024_003C_003E8__locals2.mTrigger?.Invoke(ctx.PrimaryAction, ctx.UserData);
		});
		hIDInputActionBinding.BindVisible = true;
		MLIFPOFBLAD?.FODDKIJLOPH(NLANONOBGJO.CrossPlatform | NLANONOBGJO.SwitchElementInner);
		MLIFPOFBLAD?.LMOMIDJJELJ(hIDInputActionBinding);
		DBNHKJJAILO.Add(CJDMLLCOCGH, hIDInputActionBinding);
		if (ABIEODDLDPI)
		{
			Singleton<NNIJOGMCHKA>.Instance.KNLDKFCMJKJ(hIDInputActionBinding);
		}
	}

	public void IKEIIIOPHIG(NDLPBGGFIIO.HACJFDKDGEB CJDMLLCOCGH, float CPNBFNGJGGM, float APBMMBCMFLF, Action MKGKKJDCGHO, GBFLNANHCNI MGECHKNIMJO = null, object LCHDHKPOFMB = null, GFPSHintContainer MEDBFFEIMGC = null, PPMBNIEFEDN MLIFPOFBLAD = PPMBNIEFEDN.None, int KFHKDLHKMLC = 0)
	{
		DAIBNEEEKEI CS_0024_003C_003E8__locals2 = new DAIBNEEEKEI();
		CS_0024_003C_003E8__locals2.trigger = MGECHKNIMJO;
		if (DBNHKJJAILO.TryGetValue(CJDMLLCOCGH, out var _))
		{
			Debug.LogError(CJDMLLCOCGH.ToString() + "已存在，不要重复绑定");
			return;
		}
		HIDInputActionBinding hIDInputActionBinding = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
		hIDInputActionBinding.LPGHBBNLIFA(CJDMLLCOCGH, this, MLIFPOFBLAD, KFHKDLHKMLC, LCHDHKPOFMB);
		hIDInputActionBinding.hintContainer = MEDBFFEIMGC;
		hIDInputActionBinding.DGNCKMMEILA((HIDInputActionBinding ctx) =>
		{
			CS_0024_003C_003E8__locals2.trigger?.Invoke(ctx.PrimaryAction, ctx.UserData);
		});
		hIDInputActionBinding.BindVisible = true;
		MEDBFFEIMGC?.FODDKIJLOPH(NLANONOBGJO.CrossPlatform | NLANONOBGJO.SwitchElementInner);
		MEDBFFEIMGC?.LMOMIDJJELJ(hIDInputActionBinding);
		DBNHKJJAILO.Add(CJDMLLCOCGH, hIDInputActionBinding);
		hIDInputActionBinding.FJFIIBJLFCG(CPNBFNGJGGM, APBMMBCMFLF, MKGKKJDCGHO);
		if (ABIEODDLDPI)
		{
			Singleton<NNIJOGMCHKA>.Instance.KNLDKFCMJKJ(hIDInputActionBinding);
		}
	}

	public HIDInputActionBinding KJBGGPPNMGK(NDLPBGGFIIO.HACJFDKDGEB CJDMLLCOCGH)
	{
		if (DBNHKJJAILO.TryGetValue(CJDMLLCOCGH, out var value))
		{
			return value;
		}
		return null;
	}

	public virtual void JHPBPHNNDNB()
	{
		if (ABIEODDLDPI)
		{
			return;
		}
		foreach (KeyValuePair<NDLPBGGFIIO.HACJFDKDGEB, HIDInputActionBinding> item in DBNHKJJAILO)
		{
			Singleton<NNIJOGMCHKA>.Instance.KNLDKFCMJKJ(item.Value);
		}
		Singleton<NNIJOGMCHKA>.Instance.FCGCDPGKBBI(this);
		ABIEODDLDPI = true;
		MAPONKIFLIA();
	}

	public void GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB CJDMLLCOCGH, GFPSHintContainer MLIFPOFBLAD, int KFHKDLHKMLC = 0, Action MGECHKNIMJO = null, object LCHDHKPOFMB = null)
	{
		if (DBNHKJJAILO.TryGetValue(CJDMLLCOCGH, out var _))
		{
			Debug.LogError(CJDMLLCOCGH.ToString() + "已存在，不要重复绑定");
		}
		else if (EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) is HIDInputActionBinding hIDInputActionBinding)
		{
			hIDInputActionBinding.bindingAction = KOMKEFDIANP.Click;
			hIDInputActionBinding.uiComp = MLIFPOFBLAD;
			hIDInputActionBinding.LPGHBBNLIFA(CJDMLLCOCGH, this, PPMBNIEFEDN.None, KFHKDLHKMLC, LCHDHKPOFMB);
			hIDInputActionBinding.BindVisible = true;
			MLIFPOFBLAD.FODDKIJLOPH(NLANONOBGJO.CrossPlatform | NLANONOBGJO.SwitchElementInner);
			MLIFPOFBLAD.LMOMIDJJELJ(hIDInputActionBinding);
			if (MGECHKNIMJO != null)
			{
				MLIFPOFBLAD.BOJHPNFPCHH(MGECHKNIMJO);
			}
			DBNHKJJAILO.Add(CJDMLLCOCGH, hIDInputActionBinding);
			if (ABIEODDLDPI)
			{
				Singleton<NNIJOGMCHKA>.Instance.KNLDKFCMJKJ(hIDInputActionBinding);
			}
		}
	}

	public NDJHGLCBJBB()
	{
		Init();
	}

	protected void MAPONKIFLIA()
	{
		foreach (KeyValuePair<NDLPBGGFIIO.HACJFDKDGEB, HIDInputActionBinding> item in DBNHKJJAILO)
		{
			GFPSHintContainer hintContainer;
			if (item.Value.uiComp is GFPSHintContainer gFPSHintContainer)
			{
				gFPSHintContainer.AFDKCFEGPHO();
			}
			else if ((object)(hintContainer = item.Value.hintContainer) != null)
			{
				hintContainer.AFDKCFEGPHO();
			}
		}
	}

	public abstract void OnSwitchPlatform(NDLPBGGFIIO.FGBGIFJMMGI FOMFAONJJPG);

	public virtual void ILLIIPANEOH()
	{
		if (!ABIEODDLDPI)
		{
			return;
		}
		foreach (KeyValuePair<NDLPBGGFIIO.HACJFDKDGEB, HIDInputActionBinding> item in DBNHKJJAILO)
		{
			Singleton<NNIJOGMCHKA>.Instance.IGLANPBGNKJ(item.Value);
		}
		Singleton<NNIJOGMCHKA>.Instance.GPIFNFMCDMG(this);
		ABIEODDLDPI = false;
		MAPONKIFLIA();
	}

	public void FNKMJFNDJKL(bool OLNJLCGMCGL)
	{
		CDDJKLOJGNF = OLNJLCGMCGL;
	}
}
