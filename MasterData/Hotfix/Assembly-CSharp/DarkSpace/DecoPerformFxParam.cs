using System;
using UnityEngine;

namespace DarkSpace;

[Serializable]
public struct DecoPerformFxParam
{
	public JALHLAJBIKG state;

	public uint dzAssetID;

	public NJFFPHODEDP type;

	[Range(0f, 2f)]
	public float delayTime;

	public GameObject bindNode;

	public Vector3 offset;

	public bool followBind;

	[Range(0f, 5f)]
	public int layer;

	[HideInInspector]
	public bool isCreateWithoutAsset;

	public bool OGIBJMPHBCJ()
	{
		return type == NJFFPHODEDP.Free;
	}

	public bool NDDGNALHBKD()
	{
		return type != NJFFPHODEDP.Stay;
	}

	public static DecoPerformFxParam LLHFFOMLLKP(uint DCNCKLOKFJM, uint PFLDPEJIAMA, bool NGLBMGNDDOD, bool FDHMLKMMGIF)
	{
		DecoPerformFxParam result = new DecoPerformFxParam
		{
			dzAssetID = PFLDPEJIAMA
		};
		if (!FDHMLKMMGIF)
		{
			result.type = NJFFPHODEDP.Trigger;
		}
		else if (NGLBMGNDDOD)
		{
			result.type = NJFFPHODEDP.StayRemove;
		}
		else
		{
			result.type = NJFFPHODEDP.Stay;
		}
		result.bindNode = null;
		result.delayTime = 0f;
		result.layer = 0;
		result.offset = Vector3.zero;
		result.isCreateWithoutAsset = true;
		result.state = (JALHLAJBIKG)DCNCKLOKFJM;
		result.followBind = false;
		return result;
	}

	public bool KOOAJMMPKND()
	{
		return LKPKEOCIFAI.BAKEMJHPDLG.GetDataById(dzAssetID, ignoreEmpty: true) != null;
	}
}
