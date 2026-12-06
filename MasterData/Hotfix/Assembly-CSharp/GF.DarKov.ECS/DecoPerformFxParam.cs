using System;
using UnityEngine;

namespace GF.DarKov.ECS;

[Serializable]
public struct DecoPerformFxParam
{
	public uint state;

	public uint dzAssetID;

	public BFIABEKLCLC type;

	[Range(0f, 20f)]
	public float delayTime;

	public GameObject bindNode;

	public Vector3 offset;

	public bool followBind;

	[Range(0f, 5f)]
	public int layer;

	[HideInInspector]
	public bool isCreateWithoutAsset;

	public bool NDDGNALHBKD()
	{
		return type != BFIABEKLCLC.Stay;
	}

	public bool OGIBJMPHBCJ()
	{
		return type == BFIABEKLCLC.Free;
	}

	public bool KOOAJMMPKND()
	{
		return LKPKEOCIFAI.AEKHBLAFGOA.GetDataById(dzAssetID, ignoreEmpty: true) != null;
	}

	public static DecoPerformFxParam LLHFFOMLLKP(uint DCNCKLOKFJM, uint PFLDPEJIAMA, bool NGLBMGNDDOD, bool FDHMLKMMGIF)
	{
		DecoPerformFxParam result = new DecoPerformFxParam
		{
			dzAssetID = PFLDPEJIAMA
		};
		if (!FDHMLKMMGIF)
		{
			result.type = BFIABEKLCLC.Trigger;
		}
		else if (NGLBMGNDDOD)
		{
			result.type = BFIABEKLCLC.StayRemove;
		}
		else
		{
			result.type = BFIABEKLCLC.Stay;
		}
		result.bindNode = null;
		result.delayTime = 0f;
		result.layer = 0;
		result.offset = Vector3.zero;
		result.isCreateWithoutAsset = true;
		result.state = DCNCKLOKFJM;
		result.followBind = false;
		return result;
	}
}
