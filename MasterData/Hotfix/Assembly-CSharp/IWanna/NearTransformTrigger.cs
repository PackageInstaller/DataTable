using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[Serializable]
public class NearTransformTrigger : IWannaTriggerBase
{
	public IWannaActorBase targetActor;

	[JDIMOFDFJIA]
	public int actorId;

	public Transform target;

	public GLGPCAPMLJC nearType = GLGPCAPMLJC.Circle;

	public float radius;

	public override HFHNMKGMMKO Type
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public override void IDFLDEACODM(JOFLICKAFED JDNMKPCKAOB, bool KAKPGKPKHFL = false)
	{
		base.IDFLDEACODM(JDNMKPCKAOB, KAKPGKPKHFL);
		IDictionary<string, string> dictionary = NEDKNALGBBO(JDNMKPCKAOB);
		string value = string.Empty;
		if (dictionary.TryGetValue("actorId", out value))
		{
			actorId = Convert.ToInt32(value);
		}
		if (dictionary.TryGetValue("target", out value))
		{
			target = FNOAEGPOJKD.HCNOPICJAKO(value, JDNMKPCKAOB.HFNHLPHPGOP.LFCNCMBIFOC);
			target.name = $"TriggerPoint_{Id}";
		}
		if (dictionary.TryGetValue("nearType", out value))
		{
			nearType = (GLGPCAPMLJC)Convert.ToInt32(value);
		}
		if (dictionary.TryGetValue("radius", out value))
		{
			radius = Convert.ToSingle(value);
		}
	}

	private void HNLIAAGIMNL()
	{
		if (!Application.isPlaying)
		{
			if (targetActor == null)
			{
				actorId = -1;
			}
			else
			{
				actorId = targetActor.EEIHHPDOLBF;
			}
		}
	}

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		HNLIAAGIMNL();
		if (actorId == -1)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		stringBuilder.Append($"actorId:{actorId},");
		if ((bool)target)
		{
			stringBuilder.Append($"target:{target.position.x}?{target.position.y}?{target.position.z},");
		}
		stringBuilder.Append($"nearType:{(int)nearType},");
		if (nearType == GLGPCAPMLJC.Circle)
		{
			stringBuilder.Append($"radius:{radius},");
		}
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
	}

	public override void IHBEMBHOCNM()
	{
		base.IHBEMBHOCNM();
		targetActor = FNOAEGPOJKD.GLFODBHFPEB(actorId);
	}

	protected override IGLBBNGNMDB HPEMFOAJBLD()
	{
		if (mEvent == null)
		{
			return IGLBBNGNMDB.Complete;
		}
		if (mStatus == IGLBBNGNMDB.Suspend)
		{
			IWannaActorBase wannaActorBase = MBBBKJALPHC.IMEHFOJFKKB.IHLMGPCNGDN<IWannaActorBase>(actorId);
			if (wannaActorBase == null)
			{
				return IGLBBNGNMDB.Suspend;
			}
			if (!(Vector3.Distance(wannaActorBase.transform.position, target.transform.position) <= radius))
			{
				return IGLBBNGNMDB.Suspend;
			}
		}
		return CEIFFJFKOJH();
	}
}
