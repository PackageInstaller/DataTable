using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DarkSpace;
using GF2.Message;
using UnityEngine;

public class CNDGKNIKACK : BPDMJCEPANF
{
	[CompilerGenerated]
	private bool JMAPAECGFFF__BackingField;

	[CompilerGenerated]
	private uint IKODHEKPNAL__BackingField;

	private readonly uint LBICNIOFJEB;

	private Vector3 ECIDMJLACDD;

	private Vector3 EGOIEJMOLJG;

	private Action FJPBKINKFDD;

	private Action EPPHIFBHCNG;

	private HashSet<DzCameraActionEvent> FKNKJKMBHOK = new HashSet<DzCameraActionEvent>();

	private HashSet<DzCameraActionEvent> CDDPCDJIPEL = new HashSet<DzCameraActionEvent>();

	[CompilerGenerated]
	private DzCameraMoveControlAsset KPBPJGHAFIB__BackingField;

	public bool IHBMNLAGPCO
	{
		[CompilerGenerated]
		get
		{
			return JMAPAECGFFF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JMAPAECGFFF__BackingField = value;
		}
	}

	public uint CJHFOLAPIFJ
	{
		[CompilerGenerated]
		get
		{
			return IKODHEKPNAL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IKODHEKPNAL__BackingField = value;
		}
	}

	public DzCameraMoveControlAsset ICEDNBFIGIO
	{
		[CompilerGenerated]
		get
		{
			return KPBPJGHAFIB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KPBPJGHAFIB__BackingField = value;
		}
	}

	public void POCADGMDGMN(Action LEIGMIBJIPM)
	{
		FJPBKINKFDD = LEIGMIBJIPM;
	}

	protected override void HPEMFOAJBLD()
	{
		foreach (DzCameraActionEvent item in CDDPCDJIPEL)
		{
			item.FollowId = CJHFOLAPIFJ;
		}
		foreach (DzCameraActionEvent item2 in CDDPCDJIPEL)
		{
			item2.ECEMDEHOEKN(EPPHIFBHCNG);
			item2.FollowId = CJHFOLAPIFJ;
		}
		base.HPEMFOAJBLD();
		Singleton<MessageSystemEx>.Instance.SendMessage(1110028u, this, new Tuple<Vector3, Vector3>(ECIDMJLACDD, EGOIEJMOLJG));
	}

	public Vector3 NGCMJOBNDIG()
	{
		return DMAIBPDOCDD.LHPMBLEIAIJ.CKNFLGHLLOF();
	}

	public void ECEMDEHOEKN(Action NFODJNOAHHA)
	{
		if (!IHBMNLAGPCO)
		{
			return;
		}
		foreach (DzCameraActionEvent item in ICEDNBFIGIO.dzCameraActionEvent)
		{
			if (item.CameraActionType == DzCameraActionEvent.CameraAction.解锁目标表现 && NFODJNOAHHA != null)
			{
				item.ECEMDEHOEKN(NFODJNOAHHA);
			}
		}
	}

	protected override void GMCLLBHDDGA(bool DMABCFMOFHP)
	{
		base.GMCLLBHDDGA(DMABCFMOFHP);
		FJPBKINKFDD?.Invoke();
		FJPBKINKFDD = null;
	}

	public CNDGKNIKACK(uint AAJLHNBAJEF, uint LCPLGCIEKCM = 0u, uint LDKEOIPFDLO = 0u, Action OLEFHMLNIEI = null)
	{
		LBICNIOFJEB = AAJLHNBAJEF;
		CJHFOLAPIFJ = CJHFOLAPIFJ;
		if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(LCPLGCIEKCM, out var PLJIMODMACH))
		{
			EGOIEJMOLJG = PLJIMODMACH.DIMLPEDMIBI.EKJFIIHOJHE();
		}
		if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(LDKEOIPFDLO, out var PLJIMODMACH2))
		{
			ECIDMJLACDD = PLJIMODMACH2.DIMLPEDMIBI.EKJFIIHOJHE();
		}
		EPPHIFBHCNG = OLEFHMLNIEI;
		DFBEEBEKDEK();
	}

	private void DFBEEBEKDEK()
	{
		ICEDNBFIGIO = DMAIBPDOCDD.LHPMBLEIAIJ.MGOMMHINKAG(LBICNIOFJEB);
		if (ICEDNBFIGIO == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("沒有找到运镜资源");
			return;
		}
		foreach (DzCameraActionEvent item in ICEDNBFIGIO.dzCameraActionEvent)
		{
			if (item.CameraActionType == DzCameraActionEvent.CameraAction.解锁目标表现)
			{
				CDDPCDJIPEL.Add(item);
			}
			if (item.CameraActionType == DzCameraActionEvent.CameraAction.锁定目标表现)
			{
				IHBMNLAGPCO = true;
				FKNKJKMBHOK.Add(item);
			}
		}
	}

	public CNDGKNIKACK(uint AAJLHNBAJEF, Vector3 AFEANGCIHIP, Vector3 BDBHDMGKBIC = default(Vector3), Action OLEFHMLNIEI = null, Action LEIGMIBJIPM = null)
	{
		LBICNIOFJEB = AAJLHNBAJEF;
		EGOIEJMOLJG = AFEANGCIHIP;
		ECIDMJLACDD = BDBHDMGKBIC;
		FJPBKINKFDD = LEIGMIBJIPM;
		EPPHIFBHCNG = OLEFHMLNIEI;
		DFBEEBEKDEK();
	}

	public void IKFEKJOELCN(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB)
	{
		ECIDMJLACDD = CONEILLICCH;
		EGOIEJMOLJG = JCECOLIPJCB;
	}
}
