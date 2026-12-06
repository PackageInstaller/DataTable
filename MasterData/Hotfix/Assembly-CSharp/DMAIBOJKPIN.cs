using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class DMAIBOJKPIN
{
	[CompilerGenerated]
	private Transform EIJPCJIILFC__BackingField;

	private uint AAEKHAGJFJO;

	private Transform IDELFCKBPKD;

	private Transform LKMCJFIIIBO;

	public Transform MEEDMDMIPFM
	{
		[CompilerGenerated]
		get
		{
			return EIJPCJIILFC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EIJPCJIILFC__BackingField = value;
		}
	}

	public DMAIBOJKPIN(Transform IIHMKDNGOAA)
	{
		MEEDMDMIPFM = IIHMKDNGOAA;
	}

	public void BGDEGEFKNLC(uint LLHOLOLDGHL)
	{
		string text = "mingpai_01";
		HNPDKPBBNJF.ABABFFDGNDJ(MEEDMDMIPFM, ECACABAAFDJ: false);
		switch (LLHOLOLDGHL)
		{
		case 4u:
			text = "mingpai_01";
			if (IDELFCKBPKD == null)
			{
				GameObject gameObject2 = Singleton<JIHMNDGPNMF>.Instance.IKMAHCNNMNC(text);
				if (null != gameObject2)
				{
					gameObject2.transform.SetParent(MEEDMDMIPFM, worldPositionStays: false);
					IDELFCKBPKD = gameObject2.transform;
				}
			}
			if (null != IDELFCKBPKD)
			{
				IDELFCKBPKD.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			break;
		case 5u:
			text = "mingpai_02";
			if (LKMCJFIIIBO == null)
			{
				GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.IKMAHCNNMNC(text);
				if (null != gameObject)
				{
					gameObject.transform.SetParent(MEEDMDMIPFM, worldPositionStays: false);
					LKMCJFIIIBO = gameObject.transform;
				}
			}
			if (null != LKMCJFIIIBO)
			{
				LKMCJFIIIBO.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			break;
		}
	}

	public void BODIFNDGEAL(bool JMIBAFKJDJF)
	{
		MEEDMDMIPFM.KJKHOEOBEPE(JMIBAFKJDJF);
	}
}
