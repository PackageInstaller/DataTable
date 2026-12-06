using DG.Tweening;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

public abstract class IDFDOGBMKJG : LCEJKBJDLIE, FGICJGNGFLB
{
	private GFPSNavigableGrid AMNINEPLKOB;

	private Tweener JJPGHKKCJOJ;

	private bool EFPLEAIHNAI;

	public GFPSNavigableGrid BHHDFGNPJGE => AMNINEPLKOB;

	public NavGridData MDOEPDEILIN
	{
		get
		{
			if (!(BHHDFGNPJGE == null))
			{
				return BHHDFGNPJGE.data;
			}
			return null;
		}
	}

	public bool MJODOEDNLPK => BHHDFGNPJGE.canSelInteractableFalse;

	protected NDLPBGGFIIO.BMIKAFKBLKO GOGBKHFJKGH => BHHDFGNPJGE.LFGBOOOBKOO();

	protected NEEPHDOAPOP NEPOGLICDGF => BHHDFGNPJGE.groupDirection;

	public MonoBehaviour BFDEPMFKDGP
	{
		get
		{
			return BHHDFGNPJGE.LastSelectedItem;
		}
		set
		{
			BHHDFGNPJGE.LastSelectedItem = value;
		}
	}

	public unsafe MonoBehaviour NGHOHKKMNAK
	{
		get
		{
			//IL_0004: Invalid comparison between Unknown and I4
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			if ((int)/*Error near IL_0006: Stack underflow*/ < (int)((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ / /*Error near IL_0007: Stack underflow*/!= /*Error near IL_0007: ldloc 252 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		}
		set
		{
			BHHDFGNPJGE.SelectedItem = value;
		}
	}

	public void OOFJEIMNNFE()
	{
		if (BHHDFGNPJGE.data.scrollInput != null)
		{
			BHHDFGNPJGE.data.scrollInput.enabled = BHHDFGNPJGE.InUse;
		}
	}

	public virtual LoopGridViewItem OGDIFOLALLN()
	{
		/*Error: Read out of bounds.*/;
	}

	public abstract EAHFCLCHNPL.PDGBGJBODJB IBAJPAAAHLK();

	protected virtual void FAGHHFMMNLH(bool ADONHAJJFOE = false)
	{
	}

	public virtual bool NMHODFCCHHF()
	{
		return true;
	}

	public virtual bool OGELFBACAHG(Vector3 MJKKFAGFKPA)
	{
		float num = float.PositiveInfinity;
		MonoBehaviour monoBehaviour = null;
		BHHDFGNPJGE.GetComponentsInChildren(BHHDFGNPJGE.DACGLJICHLL());
		for (int i = 0; i < BHHDFGNPJGE.DACGLJICHLL().Count; i++)
		{
			HIDInputBindPage hIDInputBindPage = BHHDFGNPJGE.DACGLJICHLL().get_Item(i);
			if (hIDInputBindPage.BAJNGKONOKI() && hIDInputBindPage.ActiveMode == CHPMMABNCFI.NavigableGrid)
			{
				RectTransform obj = hIDInputBindPage.transform as RectTransform;
				float sqrMagnitude = (obj.TransformPoint(obj.rect.center) - MJKKFAGFKPA).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					monoBehaviour = hIDInputBindPage;
				}
			}
		}
		BHHDFGNPJGE.DACGLJICHLL().Clear();
		if (monoBehaviour != null)
		{
			HPLJKFPDDLE(monoBehaviour);
			return true;
		}
		BHHDFGNPJGE.GetComponentsInChildren(BHHDFGNPJGE.BLLHLLNONJN());
		for (int j = 0; j < BHHDFGNPJGE.BLLHLLNONJN().Count; j++)
		{
			Selectable selectable = BHHDFGNPJGE.BLLHLLNONJN().get_Item(j);
			if (!(selectable.transform == BHHDFGNPJGE.transform) && selectable.BAJNGKONOKI() && (GOGBKHFJKGH != NDLPBGGFIIO.BMIKAFKBLKO.Hover || MJODOEDNLPK || selectable.interactable))
			{
				RectTransform obj2 = selectable.transform as RectTransform;
				float sqrMagnitude2 = (obj2.TransformPoint(obj2.rect.center) - MJKKFAGFKPA).sqrMagnitude;
				if (sqrMagnitude2 < num)
				{
					num = sqrMagnitude2;
					monoBehaviour = selectable;
				}
			}
		}
		BHHDFGNPJGE.BLLHLLNONJN().Clear();
		if (monoBehaviour != null)
		{
			HPLJKFPDDLE(monoBehaviour);
			return true;
		}
		return false;
	}

	public virtual bool MNCIHCNFOFJ()
	{
		bool flag = false;
		BHHDFGNPJGE.gameObject.GetComponentsInChildren(BHHDFGNPJGE.DACGLJICHLL());
		for (int num = BHHDFGNPJGE.DACGLJICHLL().Count - 1; num >= 0; num--)
		{
			HIDInputBindPage hIDInputBindPage = BHHDFGNPJGE.DACGLJICHLL().get_Item(num);
			if (hIDInputBindPage.BAJNGKONOKI() && hIDInputBindPage.ActiveMode == CHPMMABNCFI.NavigableGrid)
			{
				HPLJKFPDDLE(hIDInputBindPage);
				flag = true;
				break;
			}
		}
		if (flag)
		{
			BHHDFGNPJGE.DACGLJICHLL().Clear();
			return NGHOHKKMNAK != null;
		}
		BHHDFGNPJGE.gameObject.GetComponentsInChildren(BHHDFGNPJGE.BLLHLLNONJN());
		for (int num2 = BHHDFGNPJGE.BLLHLLNONJN().Count - 1; num2 >= 0; num2--)
		{
			Selectable selectable = BHHDFGNPJGE.BLLHLLNONJN().get_Item(num2);
			if (!(selectable.transform == BHHDFGNPJGE.transform) && selectable.navigation.mode != Navigation.Mode.None && (GOGBKHFJKGH != NDLPBGGFIIO.BMIKAFKBLKO.Hover || MJODOEDNLPK || selectable.interactable))
			{
				HPLJKFPDDLE(selectable);
				break;
			}
		}
		BHHDFGNPJGE.BLLHLLNONJN().Clear();
		return NGHOHKKMNAK != null;
	}

	public virtual void FCNJILPJJJP()
	{
	}

	public unsafe virtual object ICOGGLOKGGK()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ / /*Error near IL_0007: Stack underflow*/!= /*Error near IL_0007: ldloc 252 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void BPJPIHBMKKP(Transform CKFNLEDBAAG, bool MJCHDMEICGH = false)
	{
		Debug.LogError("暂不支持外部选中的类型");
	}

	public void HAPEFBNPIIL()
	{
		EFPLEAIHNAI = true;
	}

	public void ABMOAJOIFLO(Transform IIHMKDNGOAA, bool MJCHDMEICGH = false)
	{
		HIDInputBindPage component = IIHMKDNGOAA.GetComponent<HIDInputBindPage>();
		if (component != null && component.BAJNGKONOKI())
		{
			HPLJKFPDDLE(component);
			return;
		}
		Selectable componentInChildren = IIHMKDNGOAA.GetComponentInChildren<Selectable>();
		if (componentInChildren != null)
		{
			HPLJKFPDDLE(componentInChildren, MJCHDMEICGH);
		}
	}

	protected virtual void EANFJGHKCNK()
	{
	}

	public virtual void HPFBKDLFPIF()
	{
	}

	public void OCODHMMJIIK()
	{
		BHHDFGNPJGE.OCODHMMJIIK();
	}

	public virtual void EBIKHOOHOCH(bool EECHJBEKAJE = true)
	{
		if (!(NGHOHKKMNAK == null))
		{
			BHHDFGNPJGE.CFEHNOEHKFM(IDJOLHPECMD: false);
			GamepadInputModule.current.EBIKHOOHOCH(NGHOHKKMNAK);
			if (EECHJBEKAJE)
			{
				NGHOHKKMNAK = null;
			}
		}
	}

	public virtual void MADLFDAGOMO()
	{
		GamepadInputModule.current.NHBNEIOBBAJ(NGHOHKKMNAK, ADMMFHHDPOI: true);
	}

	public void LPGHBBNLIFA(GFPSNavigableGrid EGPEOGOAMCO, bool ADONHAJJFOE = false)
	{
		AMNINEPLKOB = EGPEOGOAMCO;
		OOFJEIMNNFE();
		FAGHHFMMNLH();
	}

	public bool FEDNPAPIMFJ()
	{
		return EFPLEAIHNAI;
	}

	public virtual bool DDEFHOLDBOF()
	{
		if (BHHDFGNPJGE.actionGroup != NDLPBGGFIIO.APACANAFENH.None)
		{
			return BHHDFGNPJGE.data.mLoopType == NavigableGridLoopMethod.Loop;
		}
		return false;
	}

	public virtual void HPLJKFPDDLE(object OIAPNLFMIFI, bool MJCHDMEICGH = false)
	{
		if (OIAPNLFMIFI is HIDInputBindPage hIDInputBindPage)
		{
			EBIKHOOHOCH();
			bool flag = hIDInputBindPage == NGHOHKKMNAK;
			NGHOHKKMNAK = hIDInputBindPage;
			BFDEPMFKDGP = NGHOHKKMNAK;
			if (MJCHDMEICGH || BHHDFGNPJGE.focusMode == NDLPBGGFIIO.BMIKAFKBLKO.Hover)
			{
				GamepadInputModule.current.HPLJKFPDDLE(hIDInputBindPage);
			}
			else if (BHHDFGNPJGE.focusMode == NDLPBGGFIIO.BMIKAFKBLKO.Click)
			{
				if (flag)
				{
					GamepadInputModule.current.HPLJKFPDDLE(hIDInputBindPage);
				}
				else
				{
					GamepadInputModule.current.NHBNEIOBBAJ(hIDInputBindPage);
				}
			}
			BHHDFGNPJGE.lastResponseComponent = null;
			EAJPPNFGPKC();
			BHHDFGNPJGE.BNBMMBDPGID();
			return;
		}
		if (OIAPNLFMIFI is Selectable selectable)
		{
			bool flag2 = selectable == NGHOHKKMNAK;
			if (!flag2)
			{
				EBIKHOOHOCH();
			}
			NGHOHKKMNAK = selectable;
			BFDEPMFKDGP = NGHOHKKMNAK;
			if (MJCHDMEICGH || BHHDFGNPJGE.focusMode == NDLPBGGFIIO.BMIKAFKBLKO.Hover)
			{
				BHHDFGNPJGE.lastResponseComponent = NGHOHKKMNAK.GetComponentInChildren<ClickResponseComponent>(includeInactive: true);
				EAJPPNFGPKC();
				GamepadInputModule.current.HPLJKFPDDLE(selectable);
				LGNFFEJIPCJ(selectable);
			}
			else if (BHHDFGNPJGE.focusMode == NDLPBGGFIIO.BMIKAFKBLKO.Click)
			{
				BHHDFGNPJGE.lastResponseComponent = NGHOHKKMNAK.GetComponentInChildren<ClickResponseComponent>(includeInactive: true);
				EAJPPNFGPKC();
				if (flag2)
				{
					GamepadInputModule.current.HPLJKFPDDLE(selectable);
				}
				else
				{
					GamepadInputModule.current.NHBNEIOBBAJ(selectable);
				}
			}
			BHHDFGNPJGE.BNBMMBDPGID();
		}
		if (BHHDFGNPJGE.NeedFirstForeground)
		{
			BHHDFGNPJGE.CFEHNOEHKFM(IDJOLHPECMD: true);
			BHHDFGNPJGE.GDFHLHNKIPL(IDJOLHPECMD: false);
		}
	}

	public virtual void AFKAKMADGHJ()
	{
	}

	public virtual bool OEMJMBAPGAO()
	{
		if (PJEMKGCDFIG())
		{
			return true;
		}
		bool flag = false;
		BHHDFGNPJGE.GetComponentsInChildren(BHHDFGNPJGE.DACGLJICHLL());
		for (int i = 0; i < BHHDFGNPJGE.DACGLJICHLL().Count; i++)
		{
			HIDInputBindPage hIDInputBindPage = BHHDFGNPJGE.DACGLJICHLL().get_Item(i);
			if (hIDInputBindPage.BAJNGKONOKI() && hIDInputBindPage.ActiveMode == CHPMMABNCFI.NavigableGrid)
			{
				HPLJKFPDDLE(hIDInputBindPage);
				flag = true;
				break;
			}
		}
		if (flag)
		{
			BHHDFGNPJGE.DACGLJICHLL().Clear();
			return NGHOHKKMNAK != null;
		}
		BHHDFGNPJGE.GetComponentsInChildren(BHHDFGNPJGE.BLLHLLNONJN());
		for (int j = 0; j < BHHDFGNPJGE.BLLHLLNONJN().Count; j++)
		{
			Selectable selectable = BHHDFGNPJGE.BLLHLLNONJN().get_Item(j);
			if (!(selectable.transform == BHHDFGNPJGE.transform) && selectable.navigation.mode != Navigation.Mode.None && selectable.BAJNGKONOKI() && (GOGBKHFJKGH != NDLPBGGFIIO.BMIKAFKBLKO.Hover || MJODOEDNLPK || selectable.interactable))
			{
				HPLJKFPDDLE(selectable);
				break;
			}
		}
		BHHDFGNPJGE.BLLHLLNONJN().Clear();
		return NGHOHKKMNAK != null;
	}

	protected void ALFBACCEAAP()
	{
		EELABBFKLPI();
		if (!(BHHDFGNPJGE.data.scrollRect == null) && ICOGGLOKGGK() != null && ICOGGLOKGGK() is MonoBehaviour monoBehaviour)
		{
			JJPGHKKCJOJ = BHHDFGNPJGE.data.scrollRect.EDLFLACPALK(monoBehaviour.transform as RectTransform, 0.5f);
		}
	}

	public virtual void GNHICEIEJMP(object OIAPNLFMIFI)
	{
		HPLJKFPDDLE(OIAPNLFMIFI, MJCHDMEICGH: true);
	}

	public virtual void PMMCMFCDMEI()
	{
		EELABBFKLPI();
	}

	protected virtual bool PJEMKGCDFIG()
	{
		return BHHDFGNPJGE.PJEMKGCDFIG();
	}

	public virtual bool CIOHBKBLNPK(MonoBehaviour MMMFCJKPJBP, int JINOKPDFADM, int HIHDCPBDGDB)
	{
		if (NGHOHKKMNAK != null && NGHOHKKMNAK is HIDInputBindPage && MMMFCJKPJBP != null && !(MMMFCJKPJBP is HIDInputBindPage))
		{
			return false;
		}
		if (MMMFCJKPJBP != null && MMMFCJKPJBP is Selectable selectable && GOGBKHFJKGH == NDLPBGGFIIO.BMIKAFKBLKO.Hover && !MJODOEDNLPK && !selectable.interactable)
		{
			return false;
		}
		if (MMMFCJKPJBP != null && MMMFCJKPJBP.BAJNGKONOKI() && MMMFCJKPJBP != NGHOHKKMNAK && MMMFCJKPJBP.OJIFOKNDGKL() == BHHDFGNPJGE)
		{
			HPLJKFPDDLE(MMMFCJKPJBP);
			return true;
		}
		if (MMMFCJKPJBP == null && NGHOHKKMNAK is KDEBPFHJBLK kDEBPFHJBLK)
		{
			kDEBPFHJBLK.ENDKKJFALOP(JINOKPDFADM, HIHDCPBDGDB);
			return true;
		}
		if (NGHOHKKMNAK != null && DDEFHOLDBOF())
		{
			switch (NEPOGLICDGF)
			{
			case NEEPHDOAPOP.Automatic:
				switch (JINOKPDFADM)
				{
				case 1:
					BFDEPMFKDGP = null;
					IFDOLALENLD();
					return OEMJMBAPGAO();
				case -1:
					IFDOLALENLD();
					return MNCIHCNFOFJ();
				}
				break;
			case NEEPHDOAPOP.Horizontal:
				switch (JINOKPDFADM)
				{
				case 1:
					BFDEPMFKDGP = null;
					IFDOLALENLD();
					return OEMJMBAPGAO();
				case -1:
					IFDOLALENLD();
					return MNCIHCNFOFJ();
				}
				break;
			case NEEPHDOAPOP.Vertical:
				switch (HIHDCPBDGDB)
				{
				case 1:
					BFDEPMFKDGP = null;
					IFDOLALENLD();
					return OEMJMBAPGAO();
				case -1:
					IFDOLALENLD();
					return MNCIHCNFOFJ();
				}
				break;
			}
		}
		return false;
	}

	public virtual void IFDOLALENLD()
	{
	}

	public void HMIAOFJIMBH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected void EELABBFKLPI()
	{
		if (JJPGHKKCJOJ != null)
		{
			JJPGHKKCJOJ.Kill();
			JJPGHKKCJOJ = null;
		}
	}

	protected void HOFNDFOIAIJ(bool EANBKAMAOAJ = false)
	{
		if (!(BHHDFGNPJGE.data.scrollRect == null) && ICOGGLOKGGK() != null && ICOGGLOKGGK() is MonoBehaviour monoBehaviour)
		{
			if (BHHDFGNPJGE.data.scrollWithAnim && !EANBKAMAOAJ)
			{
				ALFBACCEAAP();
			}
			else
			{
				BHHDFGNPJGE.data.scrollRect.FCIDLIGNAAA(monoBehaviour.transform as RectTransform);
			}
		}
	}

	public void HIJBMOANIDF()
	{
		BHHDFGNPJGE.HIJBMOANIDF();
	}

	public virtual bool NDHADJJPAMN(int JINOKPDFADM, int HIHDCPBDGDB)
	{
		if (NGHOHKKMNAK == null || !NGHOHKKMNAK.isActiveAndEnabled)
		{
			return OEMJMBAPGAO();
		}
		if (GOGBKHFJKGH == NDLPBGGFIIO.BMIKAFKBLKO.Hover && NGHOHKKMNAK is Selectable selectable && !MJODOEDNLPK && !selectable.interactable)
		{
			return OEMJMBAPGAO();
		}
		MonoBehaviour mMMFCJKPJBP = NGHOHKKMNAK;
		MonoBehaviour monoBehaviour = NGHOHKKMNAK;
		while (true)
		{
			switch (HIHDCPBDGDB)
			{
			case -1:
				monoBehaviour = monoBehaviour.OMPIEIIHDEC(LBJMPKKPCCN);
				break;
			case 1:
				monoBehaviour = monoBehaviour.DBBPCKOLHPA(LBJMPKKPCCN);
				break;
			}
			if (monoBehaviour != null)
			{
				switch (JINOKPDFADM)
				{
				case -1:
					monoBehaviour = monoBehaviour.EGOFOFJAOCP(LBJMPKKPCCN);
					break;
				case 1:
					monoBehaviour = monoBehaviour.ONJGAEPBKDM(LBJMPKKPCCN);
					break;
				}
			}
			if (monoBehaviour == null || monoBehaviour.MMEBGEMEKAN())
			{
				break;
			}
			if (PAHCEPANCHG.IFGBNHPDIAO(monoBehaviour) || monoBehaviour == NGHOHKKMNAK)
			{
				return CIOHBKBLNPK(mMMFCJKPJBP, JINOKPDFADM, HIHDCPBDGDB);
			}
		}
		mMMFCJKPJBP = monoBehaviour;
		return CIOHBKBLNPK(mMMFCJKPJBP, JINOKPDFADM, HIHDCPBDGDB);
	}

	protected virtual bool LBJMPKKPCCN(MonoBehaviour IEELGIJIDAL)
	{
		Transform transform = BHHDFGNPJGE.transform;
		Transform transform2 = IEELGIJIDAL.transform;
		if (IEELGIJIDAL is Selectable selectable && GOGBKHFJKGH == NDLPBGGFIIO.BMIKAFKBLKO.Hover && !MJODOEDNLPK && !selectable.interactable)
		{
			return false;
		}
		if (transform2 != transform)
		{
			return transform2.IsChildOf(transform);
		}
		return false;
	}

	public virtual bool MOELLDJAFMN()
	{
		return true;
	}

	public void GGMBBFPLMHH()
	{
		AMNINEPLKOB = null;
		if (JJPGHKKCJOJ != null)
		{
			JJPGHKKCJOJ.Kill();
			JJPGHKKCJOJ = null;
		}
		EANFJGHKCNK();
	}

	public virtual void EAJPPNFGPKC()
	{
		HOFNDFOIAIJ();
	}

	protected IDFDOGBMKJG()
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

	protected virtual void LGNFFEJIPCJ(Selectable OIAPNLFMIFI)
	{
		if (BHHDFGNPJGE.submitPsHintContainer == null)
		{
			return;
		}
		foreach (GFPSNavGridExtention gridExtension in BHHDFGNPJGE.gridExtensions)
		{
			if (OIAPNLFMIFI.transform.IsChildOf(gridExtension.transform))
			{
				if (gridExtension.confirmHintId == 0)
				{
					BHHDFGNPJGE.submitPsHintContainer.DMHCGNACDFI(BHHDFGNPJGE.submitHintId);
				}
				else
				{
					BHHDFGNPJGE.submitPsHintContainer.DMHCGNACDFI(gridExtension.confirmHintId);
				}
				return;
			}
		}
		if (BHHDFGNPJGE.submitHintId != 0)
		{
			BHHDFGNPJGE.submitPsHintContainer.DMHCGNACDFI(BHHDFGNPJGE.submitHintId);
		}
	}
}
