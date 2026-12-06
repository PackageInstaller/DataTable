using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

internal class EIBNHHDPMLC
{
	private class DIMCNAAEDNE
	{
		public AnimationClip JJPJFHEJFGH;

		public int FGEAMGGKPMF;

		public bool CEGLHPJPGDC;

		public List<Action<string, AnimationClip>> NBJMPICKAND;

		public DIMCNAAEDNE()
		{
			NBJMPICKAND = new List<Action<string, AnimationClip>>();
		}
	}

	private readonly Dictionary<string, DIMCNAAEDNE> EAPLFJNMAMD;

	private readonly Action<string, UnityEngine.Object, object> IFIOFLIALEI;

	private void EBLIJLKLLMJ(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		DIMCNAAEDNE dIMCNAAEDNE = LCHDHKPOFMB as DIMCNAAEDNE;
		if (!EAPLFJNMAMD.TryGetValue(LJOKKHADJFE, out var value) || value != dIMCNAAEDNE || value == null)
		{
			if (BPNAMLNEDMJ != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(BPNAMLNEDMJ);
			}
			if (dIMCNAAEDNE == null)
			{
				return;
			}
			foreach (Action<string, AnimationClip> item in dIMCNAAEDNE.NBJMPICKAND)
			{
				item?.Invoke(LJOKKHADJFE, null);
			}
			dIMCNAAEDNE.NBJMPICKAND.Clear();
			return;
		}
		value.CEGLHPJPGDC = false;
		AnimationClip animationClip = BPNAMLNEDMJ as AnimationClip;
		if (animationClip != null)
		{
			value.JJPJFHEJFGH = animationClip;
			value.FGEAMGGKPMF = value.NBJMPICKAND.Count;
			foreach (Action<string, AnimationClip> item2 in value.NBJMPICKAND)
			{
				item2?.Invoke(LJOKKHADJFE, animationClip);
			}
		}
		else
		{
			NKPCJIMOOLG.HCACLDKOOCC("AnimationClipPool: Async load failed: " + LJOKKHADJFE);
			foreach (Action<string, AnimationClip> item3 in value.NBJMPICKAND)
			{
				item3?.Invoke(LJOKKHADJFE, null);
			}
			EAPLFJNMAMD.Remove(LJOKKHADJFE);
		}
		value.NBJMPICKAND.Clear();
	}

	public int DEBAHOMGDPC(string LIDCGLCPCMA)
	{
		if (string.IsNullOrEmpty(LIDCGLCPCMA))
		{
			return -1;
		}
		string key = EHGFOKMNIIP(LIDCGLCPCMA);
		if (EAPLFJNMAMD.TryGetValue(key, out var value))
		{
			return value.FGEAMGGKPMF;
		}
		return -1;
	}

	public void PEKJGBOBMGI(string LIDCGLCPCMA, Action<string, AnimationClip> JJKNCOLEFOO)
	{
		if (string.IsNullOrEmpty(LIDCGLCPCMA))
		{
			NKPCJIMOOLG.HCACLDKOOCC("AnimationClipPool: clipPath is null or empty");
			JJKNCOLEFOO?.Invoke(LIDCGLCPCMA, null);
			return;
		}
		string text = EHGFOKMNIIP(LIDCGLCPCMA);
		if (EAPLFJNMAMD.TryGetValue(text, out var value))
		{
			if (value.JJPJFHEJFGH != null)
			{
				value.FGEAMGGKPMF++;
				JJKNCOLEFOO?.Invoke(text, value.JJPJFHEJFGH);
				return;
			}
			if (value.CEGLHPJPGDC)
			{
				value.NBJMPICKAND.Add(JJKNCOLEFOO);
				return;
			}
		}
		EPCJEBIBACP(text, JJKNCOLEFOO);
	}

	public EIBNHHDPMLC()
	{
		EAPLFJNMAMD = new Dictionary<string, DIMCNAAEDNE>();
		IFIOFLIALEI = EBLIJLKLLMJ;
	}

	public void NIJCKENBIHJ()
	{
		foreach (KeyValuePair<string, DIMCNAAEDNE> item in EAPLFJNMAMD)
		{
			DIMCNAAEDNE value = item.Value;
			if (value.JJPJFHEJFGH != null)
			{
				NKPCJIMOOLG.CKHGCCLDHFA($"AnimationClipPool: Clearing clip: {item.Key}, RefCount: {value.FGEAMGGKPMF}");
				ENDKJNKNBJF(value);
			}
		}
		EAPLFJNMAMD.Clear();
	}

	private string EHGFOKMNIIP(string LJOKKHADJFE)
	{
		return LJOKKHADJFE.Replace('\\', '/');
	}

	private AnimationClip IOLKBNIOFKK(string LJOKKHADJFE)
	{
		try
		{
			AnimationClip animationClip = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(LJOKKHADJFE);
			if (animationClip == null)
			{
				NKPCJIMOOLG.HCACLDKOOCC("AnimationClipPool: LoadSync failed: " + LJOKKHADJFE);
				return null;
			}
			DIMCNAAEDNE value = JCLJCFIBACG(animationClip);
			EAPLFJNMAMD.Add(LJOKKHADJFE, value);
			return animationClip;
		}
		catch (Exception ex)
		{
			NKPCJIMOOLG.HCACLDKOOCC("AnimationClipPool: LoadSync exception: " + LJOKKHADJFE + ", " + ex.Message);
			return null;
		}
	}

	private DIMCNAAEDNE JCLJCFIBACG(AnimationClip LPGLJLFKGKP)
	{
		return new DIMCNAAEDNE
		{
			JJPJFHEJFGH = LPGLJLFKGKP,
			FGEAMGGKPMF = 1,
			CEGLHPJPGDC = false
		};
	}

	private void EPCJEBIBACP(string LJOKKHADJFE, Action<string, AnimationClip> JJKNCOLEFOO)
	{
		DIMCNAAEDNE dIMCNAAEDNE = new DIMCNAAEDNE
		{
			CEGLHPJPGDC = true
		};
		if (JJKNCOLEFOO != null)
		{
			dIMCNAAEDNE.NBJMPICKAND.Add(JJKNCOLEFOO);
		}
		EAPLFJNMAMD.Add(LJOKKHADJFE, dIMCNAAEDNE);
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<AnimationClip>(LJOKKHADJFE, IFIOFLIALEI, dIMCNAAEDNE);
	}

	public void FHMKCEGMDNI(AnimationClip LPGLJLFKGKP, string LIDCGLCPCMA)
	{
		if (LPGLJLFKGKP == null || string.IsNullOrEmpty(LIDCGLCPCMA))
		{
			return;
		}
		string text = EHGFOKMNIIP(LIDCGLCPCMA);
		if (!EAPLFJNMAMD.TryGetValue(text, out var value) || value.JJPJFHEJFGH != LPGLJLFKGKP)
		{
			NKPCJIMOOLG.NHADPLDNKPF("AnimationClipPool: ReturnClip failed, clip not found: " + text);
			return;
		}
		value.FGEAMGGKPMF--;
		if (value.FGEAMGGKPMF < 0)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"AnimationClipPool: RefCount negative for {text}: {value.FGEAMGGKPMF}");
			value.FGEAMGGKPMF = 0;
		}
	}

	public AnimationClip ADBKIGENJJD(string LIDCGLCPCMA)
	{
		if (string.IsNullOrEmpty(LIDCGLCPCMA))
		{
			NKPCJIMOOLG.HCACLDKOOCC("AnimationClipPool: clipPath is null or empty");
			return null;
		}
		string text = EHGFOKMNIIP(LIDCGLCPCMA);
		if (EAPLFJNMAMD.TryGetValue(text, out var value))
		{
			if (value.JJPJFHEJFGH != null)
			{
				value.FGEAMGGKPMF++;
				return value.JJPJFHEJFGH;
			}
			if (value.CEGLHPJPGDC)
			{
				NKPCJIMOOLG.NHADPLDNKPF("AnimationClipPool: " + text + " is loading, cannot return sync result");
				return null;
			}
		}
		return IOLKBNIOFKK(text);
	}

	public bool MKINIKADEOM()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, DIMCNAAEDNE> item in EAPLFJNMAMD)
		{
			if (item.Value.FGEAMGGKPMF <= 0 && !item.Value.CEGLHPJPGDC)
			{
				list.Add(item.Key);
			}
		}
		foreach (string item2 in list)
		{
			DIMCNAAEDNE cBJNHMPKKCN = EAPLFJNMAMD.get_Item(item2);
			NKPCJIMOOLG.CKHGCCLDHFA("AnimationClipPool: Releasing unused clip: " + item2);
			ENDKJNKNBJF(cBJNHMPKKCN);
			EAPLFJNMAMD.Remove(item2);
		}
		return list.Count > 0;
	}

	private void ENDKJNKNBJF(DIMCNAAEDNE CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN.JJPJFHEJFGH != null)
		{
			try
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(CBJNHMPKKCN.JJPJFHEJFGH);
				NKPCJIMOOLG.GNFCOGGNDKE("AnimationClipPool: Unloaded clip: " + CBJNHMPKKCN.JJPJFHEJFGH.name);
			}
			catch (Exception ex)
			{
				NKPCJIMOOLG.HCACLDKOOCC("AnimationClipPool: UnloadAsset exception: " + ex.Message);
			}
			CBJNHMPKKCN.JJPJFHEJFGH = null;
			CBJNHMPKKCN.FGEAMGGKPMF = 0;
		}
	}

	public void FIEHMJNBJOO(string LIDCGLCPCMA)
	{
		if (string.IsNullOrEmpty(LIDCGLCPCMA))
		{
			return;
		}
		string text = EHGFOKMNIIP(LIDCGLCPCMA);
		if (EAPLFJNMAMD.TryGetValue(text, out var value))
		{
			if (value.FGEAMGGKPMF > 0)
			{
				NKPCJIMOOLG.NHADPLDNKPF($"AnimationClipPool: Releasing clip with active references: {text}, RefCount: {value.FGEAMGGKPMF}");
			}
			ENDKJNKNBJF(value);
			EAPLFJNMAMD.Remove(text);
		}
	}
}
