using System;
using System.Collections.Generic;
using MLSpace;
using UnityEngine;

namespace GF2.Physics;

public class RagdollMonitor : MonoBehaviour
{
	[Serializable]
	public class BoneDef
	{
		public GBNCEDLEFGF boneType;

		public string bonePath;

		public BoneDef()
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

	[Serializable]
	public class BoneBind
	{
		public GBNCEDLEFGF boneType;

		public Transform boneTrans;

		public BoneBind()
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

	public float HitReactionForce = 10f;

	public float RagdollDuration = 5f;

	public float RagdollForce = 10f;

	public Transform Root;

	public Animator Anim;

	public RagdollManagerGen RagdollManager;

	public List<BoneDef> BipedBoneDef = new List<BoneDef>
	{
		new BoneDef
		{
			boneType = GBNCEDLEFGF.root,
			bonePath = ""
		},
		new BoneDef
		{
			boneType = GBNCEDLEFGF.hips,
			bonePath = "Root_M"
		},
		new BoneDef
		{
			boneType = GBNCEDLEFGF.spine,
			bonePath = "Chest_M"
		},
		new BoneDef
		{
			boneType = GBNCEDLEFGF.head,
			bonePath = "Head_M"
		},
		new BoneDef
		{
			boneType = GBNCEDLEFGF.leftUpperLeg,
			bonePath = "Hip_L"
		},
		new BoneDef
		{
			boneType = GBNCEDLEFGF.leftLowerLeg,
			bonePath = "Knee_L"
		},
		new BoneDef
		{
			boneType = GBNCEDLEFGF.leftFoot,
			bonePath = "Ankle_L"
		},
		new BoneDef
		{
			boneType = GBNCEDLEFGF.rightUpperLeg,
			bonePath = "Hip_R"
		},
		new BoneDef
		{
			boneType = GBNCEDLEFGF.rightLowerLeg,
			bonePath = "Knee_R"
		},
		new BoneDef
		{
			boneType = GBNCEDLEFGF.rightFoot,
			bonePath = "Ankle_R"
		},
		new BoneDef
		{
			boneType = GBNCEDLEFGF.leftUpperArm,
			bonePath = "Shoulder_L"
		},
		new BoneDef
		{
			boneType = GBNCEDLEFGF.leftLowerArm,
			bonePath = "Elbow_L"
		},
		new BoneDef
		{
			boneType = GBNCEDLEFGF.leftHand,
			bonePath = "Wrist_L"
		},
		new BoneDef
		{
			boneType = GBNCEDLEFGF.rightUpperArm,
			bonePath = "Shoulder_R"
		},
		new BoneDef
		{
			boneType = GBNCEDLEFGF.rightLowerArm,
			bonePath = "Elbow_R"
		},
		new BoneDef
		{
			boneType = GBNCEDLEFGF.rightHand,
			bonePath = "Wrist_R"
		}
	};

	public List<BoneBind> BipedBoneBind = new List<BoneBind>();

	public List<BoneBind> HitableBoneBind = new List<BoneBind>();

	private Dictionary<Transform, BodyColliderScript> ILGHFBFHJGP = new Dictionary<Transform, BodyColliderScript>(18);

	private Rigidbody[] ACIHBMLCEOK;

	private int[] OABBEJDNIAG = new int[1];

	private void JFJIAHMJHML()
	{
		BodyColliderScript[] componentsInChildren = transform.GetComponentsInChildren<BodyColliderScript>();
		ACIHBMLCEOK = new Rigidbody[componentsInChildren.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			BodyColliderScript bodyColliderScript = componentsInChildren[i];
			if (!ILGHFBFHJGP.ContainsKey(bodyColliderScript.transform))
			{
				ILGHFBFHJGP.Add(bodyColliderScript.transform, bodyColliderScript);
			}
			ACIHBMLCEOK[i] = bodyColliderScript.GetComponent<Rigidbody>();
		}
	}

	public bool IFJABGMAMOB(Transform OFMMBJAKPIN)
	{
		return ILGHFBFHJGP.ContainsKey(OFMMBJAKPIN);
	}

	public void NKNEIOMHCII()
	{
	}

	private void OnEnable()
	{
		INLPAECDCGI();
		if (RagdollManager != null)
		{
			RagdollManager.GBHGFLMFCNK = RagdollDuration;
			RagdollManager.OnTimeEnd = JFKMMAPBIKK;
		}
	}

	public void JFKMMAPBIKK()
	{
		FNGBHECAJNF(JNFINIOCLBP: false);
		ABKPEIPNFHJ(JNFINIOCLBP: true);
		PEBIPKBIGMG(KBEBLHEANKM.HICMEDNOCNN);
	}

	public void BGIEPPBKOFO(Transform LECPGMCDNBF, Vector3 MAFGBGEHLBJ, bool BDMJAHKAFJH = false, float HNELGNMLLDC = 1f)
	{
		if (null == LECPGMCDNBF)
		{
			NKPCJIMOOLG.HCACLDKOOCC("BodyHit hitTransform is null");
		}
		else if (ILGHFBFHJGP.ContainsKey(LECPGMCDNBF))
		{
			OABBEJDNIAG[0] = ILGHFBFHJGP.get_Item(LECPGMCDNBF).index;
			MAFGBGEHLBJ.y = 0f;
			Vector3 value = MAFGBGEHLBJ.normalized * (HitReactionForce * HNELGNMLLDC);
			if (!BDMJAHKAFJH)
			{
				RagdollManager.GAAKHNOLOFK(OABBEJDNIAG, value);
			}
		}
	}

	public void INLPAECDCGI()
	{
		Anim = transform.GetComponentInChildren<Animator>();
		RagdollManager = transform.GetComponent<RagdollManagerGen>();
		Root = transform;
		JFJIAHMJHML();
	}

	public void ABKPEIPNFHJ(bool JNFINIOCLBP)
	{
		for (int i = 0; i < ACIHBMLCEOK.Length; i++)
		{
			ACIHBMLCEOK[i].isKinematic = JNFINIOCLBP;
		}
		for (int j = 0; j < RagdollManager.weaponPartCount; j++)
		{
			RagdollManager.m_WeaponParts[j].HCMFBIAELAO.isKinematic = JNFINIOCLBP;
		}
	}

	public void HIFLNHNLBHA()
	{
	}

	public void PEBIPKBIGMG(int MOOIAKONNFG)
	{
		for (int i = 0; i < ACIHBMLCEOK.Length; i++)
		{
			ACIHBMLCEOK[i].gameObject.layer = MOOIAKONNFG;
		}
		for (int j = 0; j < RagdollManager.weaponPartCount; j++)
		{
			RagdollManager.m_WeaponParts[j].PPJGFEAOAKE.gameObject.layer = MOOIAKONNFG;
		}
	}

	public void PEDBHFNEAPG()
	{
	}

	public Transform JMBCBDLONIN(GBNCEDLEFGF KCHNFGCFAOM)
	{
		foreach (BoneBind item in HitableBoneBind)
		{
			if (item.boneType == KCHNFGCFAOM)
			{
				return item.boneTrans;
			}
		}
		foreach (BoneBind item2 in BipedBoneBind)
		{
			if (item2.boneType == KCHNFGCFAOM)
			{
				return item2.boneTrans;
			}
		}
		foreach (BoneDef item3 in BipedBoneDef)
		{
			if (item3.boneType != KCHNFGCFAOM)
			{
				continue;
			}
			foreach (Transform key in ILGHFBFHJGP.Keys)
			{
				if (key.name.Equals(item3.bonePath))
				{
					return key;
				}
			}
		}
		return null;
	}

	public void FNGBHECAJNF(bool JNFINIOCLBP)
	{
		for (int i = 0; i < ACIHBMLCEOK.Length; i++)
		{
			ACIHBMLCEOK[i].detectCollisions = JNFINIOCLBP;
		}
		for (int j = 0; j < RagdollManager.weaponPartCount; j++)
		{
			RagdollManager.m_WeaponParts[j].HCMFBIAELAO.detectCollisions = JNFINIOCLBP;
		}
	}
}
