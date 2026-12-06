using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace MiniGames.TpsShoot;

public class BuffEnemy : Enemy
{
	private uint JDIOPLGDMBD;

	private float BKAHDCCPEHL;

	private float GCIOPECPNBB;

	private Transform MILNEFMHAKB;

	private GameObject PLMHMMDPCEI;

	private GameObject ANDDNOFFMJJ;

	private AAGFPNLJNJN DFGPLNFHAEB;

	private BNKDCBLCCDK HCPOADIFHII;

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (ANDDNOFFMJJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(ANDDNOFFMJJ);
		}
	}

	public override void PGHFCCEOMKG(bool DCEJBBHADLK = false)
	{
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.enemySpawner.PAHFECDCDHK(this);
		FKBEHNIDJED();
		if (PLMHMMDPCEI != null)
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.ABMBEAOGANE(PLMHMMDPCEI);
		}
	}

	protected override void AJDJGIBPJBJ()
	{
		base.AJDJGIBPJBJ();
		transform.position = battlePos.position;
		transform.forward = -Vector3.right;
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.NOJONEIBADF(out DFGPLNFHAEB, out HCPOADIFHII);
		if (DFGPLNFHAEB != null)
		{
			LoggerHelper.Info("生成了成长Buff怪，AbilityId：" + DFGPLNFHAEB.IHCHOJFOAAJ);
		}
		else if (HCPOADIFHII != null)
		{
			LoggerHelper.Info("生成了普通Buff怪，BuffId：" + HCPOADIFHII.IHCHOJFOAAJ);
		}
		BKAHDCCPEHL = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
		GCIOPECPNBB = Vector3.Distance(bornPos.position, battlePos.position) / ((float)enemyAiData.CMANGIJMOKN / 100f);
		GameObject aNDDNOFFMJJ = ANDDNOFFMJJ;
		if ((object)aNDDNOFFMJJ != null)
		{
			aNDDNOFFMJJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		string text = ((DFGPLNFHAEB != null) ? DFGPLNFHAEB.HIKCPDNGBCC : HCPOADIFHII.HIKCPDNGBCC);
		if (!string.IsNullOrEmpty(text))
		{
			if (!text.EndsWith(".prefab"))
			{
				text += ".prefab";
			}
			PLMHMMDPCEI = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.IDOCLMMMDFD(text);
			if (PLMHMMDPCEI != null)
			{
				PLMHMMDPCEI.transform.SetParent(transform);
				PLMHMMDPCEI.transform.localPosition = new Vector3(-0.1f, 0f, 0f);
				PLMHMMDPCEI.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
				PLMHMMDPCEI.transform.localScale = Vector3.one;
			}
		}
	}

	protected override void ICNEAHCIBDP()
	{
		base.ICNEAHCIBDP();
		if (hp <= 0)
		{
			if (DFGPLNFHAEB != null)
			{
				MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.BAJAIPPOELF(DFGPLNFHAEB.IHCHOJFOAAJ);
			}
			else
			{
				MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.JIOJFHNMHLF(JDIOPLGDMBD);
			}
			GameObject aNDDNOFFMJJ = ANDDNOFFMJJ;
			if ((object)aNDDNOFFMJJ != null)
			{
				aNDDNOFFMJJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
	}

	public unsafe BuffEnemy()
	{
		//IL_0004: Expected F4, but got I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(float*)(nint)/*Error near IL_0004: Stack underflow*/ = checked((nint)/*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		base.LKOLLIOIEBI(PHLIBECGKMO);
		float num = (float)enemyAiData.JIDFGOOKEEN;
		float num2 = enemyAiData.HLCBNHOOMJD;
		float num3 = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - BKAHDCCPEHL;
		if (num3 >= GCIOPECPNBB)
		{
			PGHFCCEOMKG();
			return;
		}
		float t = num3 % GCIOPECPNBB / GCIOPECPNBB;
		Vector3 position = Vector3.Lerp(bornPos.position, battlePos.position, t);
		float num4 = Mathf.Sin(MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime * num2) * num;
		position.y += num4;
		transform.position = position;
	}

	protected override void Awake()
	{
		base.Awake();
		MILNEFMHAKB = transform.Find("root/Root_M/airdrop_Bnd13");
		if (MILNEFMHAKB != null && ANDDNOFFMJJ == null)
		{
			string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_activity/Tpsshoot/Effect_Buff_Disappear.prefab";
			ANDDNOFFMJJ = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, MILNEFMHAKB);
		}
	}
}
