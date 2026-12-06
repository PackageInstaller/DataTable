using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Live2D.Cubism.Framework.MotionFade;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

public class FANCPKFENOJ : GMEEIGJNPDB
{
	public Action<int, float> MAFJOMFABGG;

	[CompilerGenerated]
	private AnimationMixerPlayable CAFDFIPOICL__BackingField;

	private PlayableGraph LKEIJBNEGPF;

	private List<MBCLOJJHOBE> JMHCNKCFPGL;

	private MDNHINNPHLJ OBILDGHDIPB;

	private CubismFadeMotionList JKIBOKOHPIC;

	private int CPODOLACLPH;

	private float DEFIIEBGCHF;

	private bool HODDDJBAJNA;

	private float FILAMCDDNBB;

	public AnimationMixerPlayable BKLDGCLHOGE
	{
		[CompilerGenerated]
		get
		{
			return CAFDFIPOICL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CAFDFIPOICL__BackingField = value;
		}
	}

	public bool CHBHOPHEGHL => HODDDJBAJNA;

	private MBCLOJJHOBE NAHNDHNOIEE(AnimationClip LPGLJLFKGKP, bool GFNOAKFPABL, float GMLNMKJCLGK = 1f)
	{
		MBCLOJJHOBE result = default;
		bool flag = true;
		int num = -1;
		AnimationEvent[] events = LPGLJLFKGKP.events;
		for (int i = 0; i < events.Length; i++)
		{
			if (!(events[i].functionName != "InstanceId"))
			{
				num = events[i].intParameter;
			}
		}
		for (int j = 0; j < JKIBOKOHPIC.MotionInstanceIds.Length; j++)
		{
			if (JKIBOKOHPIC.MotionInstanceIds[j] == num)
			{
				flag = false;
				result.Speed = GMLNMKJCLGK;
				result.StartTime = 0f;
				result.FadeInStartTime = 0f;
				result.Motion = JKIBOKOHPIC.CubismFadeMotionObjects[j];
				result.EndTime = ((result.Motion.MotionLength <= 0f) ? (-1f) : (result.StartTime + result.Motion.MotionLength / GMLNMKJCLGK));
				result.IsLooping = GFNOAKFPABL;
				result.OIHOGHDOJED = 0f;
				break;
			}
		}
		if (flag)
		{
			Debug.LogError("CubismMotionController : Not found motion from CubismFadeMotionList.");
		}
		return result;
	}

	public List<MBCLOJJHOBE> KILLPFHMHOO()
	{
		return JMHCNKCFPGL;
	}

	public void FIODBBGCHFP(bool OGLKPEKPCIA)
	{
	}

	public void NPEPDNBGLCC(int JFDBEBMJNEE, bool ABIFNFEAIOP)
	{
		if (JFDBEBMJNEE >= 0)
		{
			if (ABIFNFEAIOP)
			{
				OBILDGHDIPB.MPBPDGGLFNN.SetDuration(double.MaxValue);
			}
			else
			{
				OBILDGHDIPB.MPBPDGGLFNN.SetDuration(OBILDGHDIPB.JJPJFHEJFGH.length - 0.0001f);
			}
		}
	}

	public FANCPKFENOJ()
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

	public void KIEMPIFANIN(float HKBKMKOIBMD)
	{
		DEFIIEBGCHF = HKBKMKOIBMD;
	}

	public void BPHKHLIPFPP(float FDKFKAEHGKM)
	{
		FILAMCDDNBB += FDKFKAEHGKM;
		if (MAFJOMFABGG == null || JMHCNKCFPGL.Count != 1 || HODDDJBAJNA || OBILDGHDIPB.MPBPDGGLFNN.GetDuration() == double.MaxValue || FILAMCDDNBB <= JMHCNKCFPGL.get_Item(0).EndTime)
		{
			return;
		}
		HODDDJBAJNA = true;
		int num = -1;
		AnimationEvent[] events = OBILDGHDIPB.JJPJFHEJFGH.events;
		for (int i = 0; i < events.Length; i++)
		{
			if (!(events[i].functionName != "InstanceId"))
			{
				num = events[i].intParameter;
			}
		}
		MAFJOMFABGG(CPODOLACLPH, num);
	}

	public void HLICIHFOPJG(int JFDBEBMJNEE, float GMLNMKJCLGK)
	{
		if (JFDBEBMJNEE >= 0)
		{
			MBCLOJJHOBE value = JMHCNKCFPGL.get_Item(JFDBEBMJNEE);
			value.Speed = GMLNMKJCLGK;
			value.EndTime = (value.EndTime - Time.time) / GMLNMKJCLGK;
			JMHCNKCFPGL.set_Item(JFDBEBMJNEE, value);
			OBILDGHDIPB.OPNBBGOMKMF.SetSpeed(GMLNMKJCLGK);
			OBILDGHDIPB.MPBPDGGLFNN.SetDuration(OBILDGHDIPB.JJPJFHEJFGH.length / GMLNMKJCLGK - 0.0001f);
		}
	}

	public bool PPJDGGHGMBD()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void Update()
	{
		if (MAFJOMFABGG == null || JMHCNKCFPGL.Count != 1 || HODDDJBAJNA || OBILDGHDIPB.MPBPDGGLFNN.GetDuration() == double.MaxValue || Time.time <= JMHCNKCFPGL.get_Item(0).EndTime)
		{
			return;
		}
		HODDDJBAJNA = true;
		int num = -1;
		AnimationEvent[] events = OBILDGHDIPB.JJPJFHEJFGH.events;
		for (int i = 0; i < events.Length; i++)
		{
			if (!(events[i].functionName != "InstanceId"))
			{
				num = events[i].intParameter;
			}
		}
		MAFJOMFABGG(CPODOLACLPH, num);
	}

	public void EFEIGIOGJJM()
	{
		if (OBILDGHDIPB != null)
		{
			LKEIJBNEGPF.Disconnect(OBILDGHDIPB.OPNBBGOMKMF, 0);
			OBILDGHDIPB = null;
			HODDDJBAJNA = true;
			AOGJLPCPFGJ();
		}
	}

	public void JNAPOMNJDGI(AnimationClip LPGLJLFKGKP, bool ABIFNFEAIOP = true, float GMLNMKJCLGK = 1f)
	{
		FILAMCDDNBB = 0f;
		if (OBILDGHDIPB != null)
		{
			LKEIJBNEGPF.Disconnect(OBILDGHDIPB.OPNBBGOMKMF, 0);
		}
		OBILDGHDIPB = MDNHINNPHLJ.EMCFBFHJMNJ(LKEIJBNEGPF, LPGLJLFKGKP, ABIFNFEAIOP, GMLNMKJCLGK);
		BKLDGCLHOGE.DisconnectInput(0);
		BKLDGCLHOGE.ConnectInput(0, OBILDGHDIPB.OPNBBGOMKMF, 0);
		BKLDGCLHOGE.SetInputWeight(0, 1f);
		if (JMHCNKCFPGL.Count > 0 && JMHCNKCFPGL.get_Item(JMHCNKCFPGL.Count - 1).Motion != null)
		{
			MBCLOJJHOBE value = JMHCNKCFPGL.get_Item(JMHCNKCFPGL.Count - 1);
			int num = 0;
			float num2 = (float)num + value.Motion.FadeOutTime;
			if (num2 < 0f || num2 < value.EndTime)
			{
				value.EndTime = num2;
			}
			while (value.IsLooping && !(value.StartTime + value.Motion.MotionLength >= (float)num))
			{
				value.StartTime += value.Motion.MotionLength;
			}
			JMHCNKCFPGL.set_Item(JMHCNKCFPGL.Count - 1, value);
		}
		MBCLOJJHOBE item = NAHNDHNOIEE(LPGLJLFKGKP, ABIFNFEAIOP, GMLNMKJCLGK);
		JMHCNKCFPGL.Add(item);
		HODDDJBAJNA = false;
	}

	public void AOGJLPCPFGJ()
	{
		for (int num = JMHCNKCFPGL.Count - 1; num >= 0; num--)
		{
			MONEBKPEEGH(num);
		}
	}

	public bool FAEGDNFPKJC()
	{
		return true;
	}

	public float GFLIIJJKJKH()
	{
		return DEFIIEBGCHF;
	}

	public void GGDJNBLADFD(AnimationClip LPGLJLFKGKP, bool ABIFNFEAIOP = true, float GMLNMKJCLGK = 1f)
	{
		if (OBILDGHDIPB != null)
		{
			LKEIJBNEGPF.Disconnect(OBILDGHDIPB.OPNBBGOMKMF, 0);
		}
		OBILDGHDIPB = MDNHINNPHLJ.EMCFBFHJMNJ(LKEIJBNEGPF, LPGLJLFKGKP, ABIFNFEAIOP, GMLNMKJCLGK);
		BKLDGCLHOGE.DisconnectInput(0);
		BKLDGCLHOGE.ConnectInput(0, OBILDGHDIPB.OPNBBGOMKMF, 0);
		BKLDGCLHOGE.SetInputWeight(0, 1f);
		if (JMHCNKCFPGL.Count > 0 && JMHCNKCFPGL.get_Item(JMHCNKCFPGL.Count - 1).Motion != null)
		{
			MBCLOJJHOBE value = JMHCNKCFPGL.get_Item(JMHCNKCFPGL.Count - 1);
			float time = Time.time;
			float num = time + value.Motion.FadeOutTime;
			if (num < 0f || num < value.EndTime)
			{
				value.EndTime = num;
			}
			while (value.IsLooping && !(value.StartTime + value.Motion.MotionLength >= time))
			{
				value.StartTime += value.Motion.MotionLength;
			}
			JMHCNKCFPGL.set_Item(JMHCNKCFPGL.Count - 1, value);
		}
		MBCLOJJHOBE item = NNFGDNGAKKI(LPGLJLFKGKP, ABIFNFEAIOP, GMLNMKJCLGK);
		JMHCNKCFPGL.Add(item);
		HODDDJBAJNA = false;
	}

	public static FANCPKFENOJ KMEGIIAGBKN(PlayableGraph GOCKCDLBLJJ, CubismFadeMotionList AHCGEPJAHDG, int DBCJOJGIAGB, float OAIDMEOCCFE = 1f)
	{
		return new FANCPKFENOJ
		{
			LKEIJBNEGPF = GOCKCDLBLJJ,
			JKIBOKOHPIC = AHCGEPJAHDG,
			CPODOLACLPH = DBCJOJGIAGB,
			DEFIIEBGCHF = OAIDMEOCCFE,
			HODDDJBAJNA = true,
			OBILDGHDIPB = null,
			JMHCNKCFPGL = new List<MBCLOJJHOBE>(),
			BKLDGCLHOGE = AnimationMixerPlayable.Create(GOCKCDLBLJJ, 1)
		};
	}

	private MBCLOJJHOBE NNFGDNGAKKI(AnimationClip LPGLJLFKGKP, bool GFNOAKFPABL, float GMLNMKJCLGK = 1f)
	{
		MBCLOJJHOBE result = default;
		bool flag = true;
		int num = -1;
		AnimationEvent[] events = LPGLJLFKGKP.events;
		for (int i = 0; i < events.Length; i++)
		{
			if (!(events[i].functionName != "InstanceId"))
			{
				num = events[i].intParameter;
			}
		}
		for (int j = 0; j < JKIBOKOHPIC.MotionInstanceIds.Length; j++)
		{
			if (JKIBOKOHPIC.MotionInstanceIds[j] == num)
			{
				flag = false;
				result.Speed = GMLNMKJCLGK;
				result.StartTime = Time.time;
				result.FadeInStartTime = Time.time;
				result.Motion = JKIBOKOHPIC.CubismFadeMotionObjects[j];
				result.EndTime = ((result.Motion.MotionLength <= 0f) ? (-1f) : (result.StartTime + result.Motion.MotionLength / GMLNMKJCLGK));
				result.IsLooping = GFNOAKFPABL;
				result.OIHOGHDOJED = 0f;
				break;
			}
		}
		if (flag)
		{
			Debug.LogError("CubismMotionController : Not found motion from CubismFadeMotionList.");
		}
		return result;
	}

	public void MONEBKPEEGH(int JFDBEBMJNEE)
	{
		JMHCNKCFPGL.RemoveAt(JFDBEBMJNEE);
	}
}
