using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace IWanna;

public abstract class IWannaActorBase : Actor, global::CFCGMJDLKLG<HFOOOIFCDGM>
{
	public IWannaStageGroupSaveContext GameSave = IWannaGameSave.Instance?.GameSave;

	public GJEIOACLKKK PHAJDKIGDHM => LKPKEOCIFAI.IOGPEGCCEAF.GetDataById(GameSave.StartStage);

	public IWannaBlackboardBase CCJOJNIGGBE => LIDAOPJEMCN<IWannaBlackboardBase>();

	public virtual void OBLOOBGBCDO(Dictionary<string, bool> FJOHFBDLKDH)
	{
	}

	public bool HGBHMBPHKEE(HAFEAFKOIAH LCHEENAAGGA)
	{
		return CCJOJNIGGBE.HGBHMBPHKEE(LCHEENAAGGA);
	}

	public bool PLMDNFIBIJF(HAFEAFKOIAH LCHEENAAGGA)
	{
		return CCJOJNIGGBE.PLMDNFIBIJF(LCHEENAAGGA);
	}

	public void HNEKPLEGCMB(HAFEAFKOIAH LCHEENAAGGA)
	{
		CCJOJNIGGBE.HNEKPLEGCMB(LCHEENAAGGA);
	}

	public virtual void IDFLDEACODM(HFOOOIFCDGM JDNMKPCKAOB, bool KAKPGKPKHFL = false)
	{
		bool flag = false;
		if (JDNMKPCKAOB.CEGOMBCLFEM is BOEIJKNDKFP bOEIJKNDKFP)
		{
			IMMJDDPMPDO = bOEIJKNDKFP.EEIHHPDOLBF;
			CCJOJNIGGBE.rebornReset = bOEIJKNDKFP.JILLNHKEAKG;
			if (!MFOJJCADFLK.FNGCCMMKDEK(bOEIJKNDKFP.GEPGONNMGBP))
			{
				gameObject.name = bOEIJKNDKFP.GEPGONNMGBP;
			}
			CJPDJIOEMOI(bOEIJKNDKFP.CEGOMBCLFEM, KAKPGKPKHFL);
			MCNPACNFFDG(bOEIJKNDKFP.KGCGOMHGGGG);
			flag = !bOEIJKNDKFP.OKCOGEMNMOH;
		}
		else if (JDNMKPCKAOB.CEGOMBCLFEM is MEGCAEFGOOC mEGCAEFGOOC)
		{
			IMMJDDPMPDO = (int)mEGCAEFGOOC.MAGGIFBPLNC;
			CCJOJNIGGBE.rebornReset = mEGCAEFGOOC.JILLNHKEAKG == 1;
			if (!MFOJJCADFLK.FNGCCMMKDEK(mEGCAEFGOOC.GEPGONNMGBP))
			{
				gameObject.name = mEGCAEFGOOC.GEPGONNMGBP;
			}
			CJPDJIOEMOI(mEGCAEFGOOC.NEMCFNGIKKB);
			MCNPACNFFDG(mEGCAEFGOOC.LKBKJBOPILJ);
			flag = !mEGCAEFGOOC.OKCOGEMNMOH;
		}
		if (!KAKPGKPKHFL)
		{
			CCJOJNIGGBE.LENNFMJDCAJ();
			CCJOJNIGGBE.disableInitialize = !flag;
			PCBBDGAIFOF(flag);
		}
		else
		{
			CCJOJNIGGBE.disableInitialize = !flag;
			OBLOOBGBCDO(new Dictionary<string, bool>());
		}
	}

	protected override void COMNJODKHHH()
	{
		base.COMNJODKHHH();
		GPMKOHNCPAA();
	}

	public void PKBJDDMKOOD(HAFEAFKOIAH LCHEENAAGGA)
	{
		CCJOJNIGGBE.PKBJDDMKOOD(LCHEENAAGGA);
	}

	public static IWannaActorBase GMBACJEEACH(GameObject JLFPBEAAJPL)
	{
		if (JLFPBEAAJPL == null)
		{
			return null;
		}
		IWannaActorBase wannaActorBase = JLFPBEAAJPL.GetComponent<IWannaActorBase>();
		if (wannaActorBase == null)
		{
			wannaActorBase = JLFPBEAAJPL.transform.GetComponentInParent<IWannaActorBase>();
		}
		return wannaActorBase;
	}

	protected void MCNPACNFFDG(IDictionary<uint, string> OEOMIOFHMKD)
	{
		foreach (KeyValuePair<uint, string> item in OEOMIOFHMKD)
		{
			IWannaActorTriggerEvent wannaActorTriggerEvent = new IWannaActorTriggerEvent();
			List<uint> list = (from s in item.Value.Split('?').Where((string s) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
					if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0007: Unknown opcode: 0xC7*/;
				})
				select uint.Parse(s)).ToList();
			wannaActorTriggerEvent.actorEvent = (BMPBEDMIFDM)item.Key;
			int num = 0;
			if (wannaActorTriggerEvent.actorEvent == BMPBEDMIFDM.OnTriggerEvent)
			{
				num++;
				wannaActorTriggerEvent.TriggerId = list.get_Item(0);
			}
			if (wannaActorTriggerEvent.actorEvent == BMPBEDMIFDM.OnPlayerInput)
			{
				num++;
				wannaActorTriggerEvent.Input = (BBIJOFNPKHE)list.get_Item(0);
			}
			if (wannaActorTriggerEvent.actorEvent == BMPBEDMIFDM.OnTimerIDEvent)
			{
				num++;
				wannaActorTriggerEvent.TimerID = list.get_Item(0);
			}
			for (int num2 = num; num2 < list.Count; num2++)
			{
				TriggerBase triggerBase = CEGJEFDDHMG.JMKKFPFHDNP(list.get_Item(num2));
				if (triggerBase != null && triggerBase.BindMono != null)
				{
					wannaActorTriggerEvent.triggers.Add(triggerBase.BindMono);
				}
			}
			wannaActorTriggerEvent.BindActor = this;
			CCJOJNIGGBE.triggerEvents.Add(wannaActorTriggerEvent);
		}
	}

	public virtual IReadOnlyDictionary<string, string> AGGLMABDLHD()
	{
		/*Error: Read out of bounds.*/;
	}

	public void OBLEOBCPNCO(JMCDNJHENIL JDNMKPCKAOB, StringBuilder MKBCPAMGEJG)
	{
		MKBCPAMGEJG.Append("id:" + IMMJDDPMPDO + ",");
		MKBCPAMGEJG.Append($"actorLayer:{(int)DNHJLDIDFHK()},");
	}

	public override bool LBEEPJJMOLP()
	{
		return PLMDNFIBIJF(HAFEAFKOIAH.HIDE);
	}

	public void PCBBDGAIFOF(bool KGLHBNLBMMA)
	{
		if (KGLHBNLBMMA)
		{
			HNEKPLEGCMB(HAFEAFKOIAH.HIDE);
		}
		else
		{
			PKBJDDMKOOD(HAFEAFKOIAH.HIDE);
		}
		gameObject.SetActive(KGLHBNLBMMA);
	}

	protected virtual void GPMKOHNCPAA()
	{
		CCJOJNIGGBE.GOGOCCHAPGB();
	}

	public virtual void GPLGEMBAHGG(JMCDNJHENIL JDNMKPCKAOB, StringBuilder MKBCPAMGEJG)
	{
	}

	public void OKOPLNFOENC(JMCDNJHENIL JDNMKPCKAOB)
	{
		IMMJDDPMPDO = (int)JDNMKPCKAOB.CJAMMAIGGOK();
	}

	public override bool AFGJDJJPBKG()
	{
		return DNHJLDIDFHK() == JCBJLMJPPFG.IWannaPlayer;
	}

	public virtual bool INHBBENLKAH()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	protected virtual void CJPDJIOEMOI(IDictionary<string, string> MJEDJNCLCDE, bool KAKPGKPKHFL = false)
	{
		CCJOJNIGGBE.OHKDJFJFJNC(MJEDJNCLCDE, KAKPGKPKHFL);
	}

	public override void BMGOEFGHKCE()
	{
		CCJOJNIGGBE.PFKGEGHCGAG();
		base.BMGOEFGHKCE();
		FNOAEGPOJKD.GCCMABMJBBD(gameObject);
	}

	public virtual bool DHCJIBKENDH()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual bool AEJLGGOJNPJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	public virtual StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		CCJOJNIGGBE.HOGNPFPLAKF(stringBuilder);
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		GPLGEMBAHGG(JDNMKPCKAOB, stringBuilder);
		return stringBuilder;
	}
}
