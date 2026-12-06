using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;

public class HMNANIPIBCB : LDLCHBMNCCJ
{
	[CompilerGenerated]
	private sealed class PCPBJJLMCDL
	{
		public HMNANIPIBCB _003C_003E4__this;

		public GameObject obj;

		internal void FEHKHEHEMHH(bool isSkip)
		{
			_003C_003E4__this.AJMCIBLFABG(obj);
		}

		public PCPBJJLMCDL()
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

	[CompilerGenerated]
	private sealed class LHBIBOAKLJH
	{
		public HMNANIPIBCB _003C_003E4__this;

		public PlayableDirector timeline;

		public LHBIBOAKLJH()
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

		internal void AMFAJNJBAJJ(object o)
		{
			_003C_003E4__this.AJMCIBLFABG(timeline.gameObject);
		}
	}

	private JEFGBJOBDBH NOGLGPDIPMB;

	private readonly HashSet<uint> IGKPIHBBPLF = new HashSet<uint>();

	private AJKNCHEJGEA OIAOCPDJJAE;

	private Action<bool> NDGDNLFMGCD;

	private bool OIANCODAOHC;

	public void NHDEKEBNKEJ(JEFGBJOBDBH ELJIKHJNFFN)
	{
		NOGLGPDIPMB = ELJIKHJNFFN;
	}

	private void AJMCIBLFABG(GameObject HKPFCJPBJHF)
	{
		if (!OIANCODAOHC)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[B_LOG] 暗区 Boss未播放 直接结束");
			return;
		}
		HKPFCJPBJHF.GetComponent<LODCustomGroup>()?.FOILKELLMPC(1);
		if (NOGLGPDIPMB.LCJGEJKPIFD != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(110090u, NOGLGPDIPMB.LCJGEJKPIFD.IHCHOJFOAAJ);
		}
		DMAIBPDOCDD.CNEGNMJOJDI.MMPMEHFGKDJ(KCILNKKMMAA: false, MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.OpenCamera);
		Singleton<MessageSystemEx>.Instance.SendMessage(74u, true);
		Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.Default);
		Singleton<MessageSystemEx>.Instance.SendMessage(610u, 0);
		Singleton<MessageSystemEx>.Instance.SendMessage(1110023u, true, PJEPAAIAIOC.IEJKCDBPJPD.BossTimeLine);
		Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, true, CPNPJMDIHLD.BossSpawn);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object o) =>
		{
			DMAIBPDOCDD.LHPMBLEIAIJ.EMOMMGJJGHF(AMKFHCNBOGD.BossPerform);
			LoggerHelper.Info("[B_LOG] 暗区 Boss展示结束");
		});
		OIANCODAOHC = false;
		OIAOCPDJJAE?.OFCHJEBIIKP();
		NDGDNLFMGCD?.Invoke(obj: true);
		BBOKEBCAHJJ();
	}

	public void PADJHECFOCO(string IDCDGIOHPGO, Action<bool> LEIGMIBJIPM)
	{
		PCPBJJLMCDL CS_0024_003C_003E8__locals6 = new PCPBJJLMCDL();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		NDGDNLFMGCD = LEIGMIBJIPM;
		if (IGKPIHBBPLF.Contains(NOGLGPDIPMB.HCJPPENCLFB))
		{
			LEIGMIBJIPM?.Invoke(obj: false);
			return;
		}
		if (!NOGLGPDIPMB.OOEKJPHDLEG)
		{
			IGKPIHBBPLF.Add(NOGLGPDIPMB.HCJPPENCLFB);
		}
		CS_0024_003C_003E8__locals6.obj = NOGLGPDIPMB.EHINKEJEODJ;
		DBNDIBNJOFD(CS_0024_003C_003E8__locals6.obj);
		if (!JJIHCAPFEHO.DPKCMOCMNLC(CS_0024_003C_003E8__locals6.obj, IDCDGIOHPGO, NOGLGPDIPMB.LCJGEJKPIFD, JENDLMKAFDD, (bool isSkip) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.AJMCIBLFABG(CS_0024_003C_003E8__locals6.obj);
		}, OIDKCNNNIPI: false))
		{
			LEIGMIBJIPM?.Invoke(obj: false);
		}
	}

	private void JENDLMKAFDD(PlayableDirector HKPFCJPBJHF)
	{
		LHBIBOAKLJH CS_0024_003C_003E8__locals6 = new LHBIBOAKLJH();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.timeline = HKPFCJPBJHF;
		if (OIANCODAOHC)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[B_LOG] 暗区 Boss已经播放 未结束再次播放");
			return;
		}
		OIANCODAOHC = true;
		CS_0024_003C_003E8__locals6.timeline.GetComponent<LODCustomGroup>()?.FOILKELLMPC(0);
		DMAIBPDOCDD.LHPMBLEIAIJ.FCEGFNAPGHC(AMKFHCNBOGD.BossPerform);
		LoggerHelper.Info("[B_LOG] 暗区 Boss展示开始");
		if (NOGLGPDIPMB.LCJGEJKPIFD != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(110089u, NOGLGPDIPMB.LCJGEJKPIFD.IHCHOJFOAAJ);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1000079u, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, false, CPNPJMDIHLD.BossSpawn);
		Singleton<MessageSystemEx>.Instance.SendMessage(74u, false);
		Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.Default);
		Singleton<MessageSystemEx>.Instance.SendMessage(642u, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(1110023u, false, PJEPAAIAIOC.IEJKCDBPJPD.BossTimeLine);
		DMAIBPDOCDD.CNEGNMJOJDI.MMPMEHFGKDJ(KCILNKKMMAA: true, MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.OpenCamera);
		float num = 2f;
		OIAOCPDJJAE = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL((float)CS_0024_003C_003E8__locals6.timeline.duration + num, (object o) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.AJMCIBLFABG(CS_0024_003C_003E8__locals6.timeline.gameObject);
		});
	}

	private void DBNDIBNJOFD(GameObject BPNAMLNEDMJ)
	{
		CinemachineVirtualCamera componentInChildren = BPNAMLNEDMJ.GetComponentInChildren<CinemachineVirtualCamera>();
		if (componentInChildren != null)
		{
			componentInChildren.Priority = 11;
		}
	}

	private void BBOKEBCAHJJ()
	{
		NOGLGPDIPMB.NIJCKENBIHJ();
		NDGDNLFMGCD = null;
		OIANCODAOHC = false;
		OIAOCPDJJAE = null;
	}
}
