using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[Serializable]
public class SpawnPortalAction : IWannaTriggerActionBase
{
	public Transform target;

	public int portalId;

	public OCELDMPGJOK portalType;

	public override FOHNHKDCDHO Type
	{
		get
		{
			/*Error: Read out of bounds.*/;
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
		if (DMLAAAJAFLL.TryGetValue("portalId", out value))
		{
			portalId = Convert.ToInt32(value);
		}
		if (DMLAAAJAFLL.TryGetValue("portalType", out value))
		{
			portalType = (OCELDMPGJOK)Convert.ToInt32(value);
		}
	}

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"TargetPos:{target.position.x}?{target.position.y}?{target.position.z},");
		stringBuilder.Append($"portalId:{portalId},");
		stringBuilder.Append($"portalType:{(int)portalType},");
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
	}

	public override bool DGFCIHCNDKP()
	{
		CEJOAJIBBKA cEJOAJIBBKA = CEJOAJIBBKA.KIOMHMGBHLJ(JCBJLMJPPFG.IWannaPortal);
		cEJOAJIBBKA.NNLHJDLIEEP((AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ as IWannaStage).Context.IAGBMBEDEGG, target.position, Vector3.one, Quaternion.identity);
		cEJOAJIBBKA.ANGNGENECDN(new OFPAIGOFAAE
		{
			FPBOMKNAHOB = portalType,
			LBKDFGJBJCF = portalId
		});
		cEJOAJIBBKA.DGFCIHCNDKP();
		return true;
	}

	public override void GGMBBFPLMHH()
	{
	}
}
