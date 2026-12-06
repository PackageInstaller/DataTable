using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[Serializable]
public class SpawnWalkerAction : IWannaTriggerActionBase
{
	public Transform target;

	public override FOHNHKDCDHO Type
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override bool DGFCIHCNDKP()
	{
		CEJOAJIBBKA cEJOAJIBBKA = CEJOAJIBBKA.KIOMHMGBHLJ(JCBJLMJPPFG.IWannaWalker);
		cEJOAJIBBKA.NNLHJDLIEEP((AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ as IWannaStage).Context.IAGBMBEDEGG, target.position, Vector3.one, Quaternion.identity);
		cEJOAJIBBKA.DGFCIHCNDKP();
		return true;
	}

	public override void GGMBBFPLMHH()
	{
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
