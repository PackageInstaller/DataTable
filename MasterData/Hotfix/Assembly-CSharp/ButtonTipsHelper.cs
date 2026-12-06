using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonTipsHelper : MonoBehaviour
{
	public enum KPCINCKICDN
	{
		POPUP,
		PPT
	}

	public Action onClick;

	public KPCINCKICDN mTipsType = KPCINCKICDN.PPT;

	public int title;

	public int id;

	private void Awake()
	{
		GetComponent<Button>().onClick.AddListener(() =>
		{
			if (onClick != null)
			{
				onClick();
			}
			switch (mTipsType)
			{
			case KPCINCKICDN.POPUP:
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(title), HOMJKCMHFCE.OEFJKLGKDEC(id), MessageBox.MNHIMMPCGOE.eMidBtn);
				break;
			case KPCINCKICDN.PPT:
				if (Singleton<EAEEOLAIHFF>.Instance.DMKJADKIIBF(OLPOAGEFGMA.All).IndexOf((uint)id) != -1)
				{
					OIEOAAKHNDM lCHDHKPOFMB = new OIEOAAKHNDM
					{
						NIGNAOPNOIE = (uint)id
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuidePPTDialog, lCHDHKPOFMB);
				}
				else
				{
					DLHAOHNLNBL lCHDHKPOFMB2 = new DLHAOHNLNBL
					{
						NIGNAOPNOIE = id
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComGuideDialogV2PPT, lCHDHKPOFMB2);
				}
				break;
			}
		});
	}

	[CompilerGenerated]
	private void FCMDJJJOOMD()
	{
		if (onClick != null)
		{
			onClick();
		}
		switch (mTipsType)
		{
		case KPCINCKICDN.POPUP:
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(title), HOMJKCMHFCE.OEFJKLGKDEC(id), MessageBox.MNHIMMPCGOE.eMidBtn);
			break;
		case KPCINCKICDN.PPT:
			if (Singleton<EAEEOLAIHFF>.Instance.DMKJADKIIBF(OLPOAGEFGMA.All).IndexOf((uint)id) != -1)
			{
				OIEOAAKHNDM lCHDHKPOFMB = new OIEOAAKHNDM
				{
					NIGNAOPNOIE = (uint)id
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuidePPTDialog, lCHDHKPOFMB);
			}
			else
			{
				DLHAOHNLNBL lCHDHKPOFMB2 = new DLHAOHNLNBL
				{
					NIGNAOPNOIE = id
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComGuideDialogV2PPT, lCHDHKPOFMB2);
			}
			break;
		}
	}
}
