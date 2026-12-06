using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class OMPNKEBMMJI : global::IDMLPJNFGGC<OMPNKEBMMJI>
{
	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		return NKBNNLJBDCN.EventTask;
	}

	public override void PLHFJANIKPL()
	{
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/EventTask";
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(6009u, LKJBPDPHDAB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6011u, LKJBPDPHDAB);
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		uint num = 0u;
		if (LKPKEOCIFAI.HEGMKLOFHBM.GetDataById(BBADBPKMNDA) == null)
		{
			return 0u;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.HEGMKLOFHBM.GetDataById(BBADBPKMNDA).BJHIGAPDGBP;
		if (repeatedField == null)
		{
			return 0u;
		}
		List<HAJPDBCPEJG> list = repeatedField.Select((uint id) => LKPKEOCIFAI.NHLDDIDODAE.GetDataById(id)).ToList();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.EventTask, list.get_Item(num2).IHCHOJFOAAJ) == PNJFNFMIEAA.CanReceive)
			{
				num++;
			}
		}
		return num;
	}

	public override void PDMONGPIPCG()
	{
	}

	private void LKJBPDPHDAB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LPMJBJNIIGE();
	}

	public override void FCJANODCMOJ()
	{
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override void HIEEPMPIBJD()
	{
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override void AFKBACPDFDO()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(6009u, LKJBPDPHDAB);
		Singleton<MessageSystemEx>.Instance.AddListener(6011u, LKJBPDPHDAB);
	}
}
