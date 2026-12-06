using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[Serializable]
public class SpawnPlayerAction : IWannaTriggerActionBase
{
	public Transform target;

	public override FOHNHKDCDHO Type
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	protected override void BBPHGANHJIP(IEOCGBMOEHB JDNMKPCKAOB, IDictionary<string, string> DMLAAAJAFLL)
	{
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("TargetPos", out value))
		{
			string[] array = value.Split('?');
			target = FNOAEGPOJKD.KBHGDMJNMBN(JDNMKPCKAOB.HFNHLPHPGOP.LFCNCMBIFOC);
			target.name = $"ActionPoint_{Id}";
			target.transform.position = new Vector3(Convert.ToSingle(array[0]), Convert.ToSingle(array[1]), Convert.ToSingle(array[2]));
		}
	}

	public override void GGMBBFPLMHH()
	{
	}

	public override bool DGFCIHCNDKP()
	{
		IWannaPlayerActor wannaPlayerActor = AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ.StageDB.FFIDBACBGBP<IWannaPlayerActor>("STAGE_PLAYER_ACTOR");
		if (wannaPlayerActor != null)
		{
			wannaPlayerActor.transform.position = target.position;
			return true;
		}
		return true;
	}

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"TargetPos:{target.position.x}?{target.position.y}?{target.position.z},");
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
	}
}
