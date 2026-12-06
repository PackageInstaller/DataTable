using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Animancer;
using UnityEngine;

public static class EOLHKDODFNK
{
	private const string OBMPCABEPHF = "[AimBlendProbe]";

	private const float DCDMJIOIECF = 25f;

	private const float GNELPBLLNMI = 0.05f;

	private static readonly HashSet<string> GNBFJMHJLJK = new HashSet<string>();

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void DDFILLABJKL(NOIBENINIII AGFOOEIJDHF, int DBCJOJGIAGB, string BFGHLAPMFDM, bool HDPIJHAJBJG, float EAMNAIPIAHK, float MFMNMJKDOCC, float HCPINPGLEFJ, float LEJJMMPNBIO, AnimancerState DCNCKLOKFJM)
	{
		if (!KEKMGHHKDDM(AGFOOEIJDHF))
		{
			return;
		}
		Vector2 vector = new Vector2(EAMNAIPIAHK, MFMNMJKDOCC);
		Vector2 vector2 = new Vector2(HCPINPGLEFJ, LEJJMMPNBIO);
		bool flag = HDPIJHAJBJG && vector.sqrMagnitude > 0.0001f;
		if (vector2.sqrMagnitude <= 0.0001f)
		{
			if (flag)
			{
				NHADPLDNKPF(AGFOOEIJDHF, "param.zero layer=" + DBCJOJGIAGB + " slot=" + BFGHLAPMFDM + " prev=" + JBJPFBMFINL(vector) + ALFGMALPGEP(DCNCKLOKFJM));
			}
			return;
		}
		if (Mathf.Abs(vector2.magnitude - 1f) > 0.05f)
		{
			NHADPLDNKPF(AGFOOEIJDHF, "param.mag layer=" + DBCJOJGIAGB + " slot=" + BFGHLAPMFDM + " mag=" + vector2.magnitude.ToString("F3") + " cur=" + JBJPFBMFINL(vector2));
		}
		if (flag)
		{
			float num = Vector2.Angle(vector, vector2);
			if (num > 25f)
			{
				NHADPLDNKPF(AGFOOEIJDHF, "param.jump layer=" + DBCJOJGIAGB + " slot=" + BFGHLAPMFDM + " dAngle=" + num.ToString("F1") + " prev=" + JBJPFBMFINL(vector) + " cur=" + JBJPFBMFINL(vector2) + ALFGMALPGEP(DCNCKLOKFJM));
			}
		}
	}

	private static string ALFGMALPGEP(AnimancerState DCNCKLOKFJM)
	{
		if (!(DCNCKLOKFJM is MixerState<Vector2> mixerState))
		{
			return " w=notMixer";
		}
		StringBuilder stringBuilder = new StringBuilder(64);
		stringBuilder.Append(" w=");
		int childCount = mixerState.ChildCount;
		for (int i = 0; i < childCount; i++)
		{
			AnimancerState child = mixerState.GetChild(i);
			stringBuilder.Append((child != null) ? child.Weight.ToString("F2") : "-").Append((i + 1 < childCount) ? "," : string.Empty);
		}
		return stringBuilder.ToString();
	}

	private static bool KEKMGHHKDDM(NOIBENINIII AGFOOEIJDHF)
	{
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AimBlendProbe) && AGFOOEIJDHF != null)
		{
			return AGFOOEIJDHF.EOOGFICNNAN == GAOIAFMJJNA.UnitCharacter;
		}
		return false;
	}

	private static void GNFCOGGNDKE(NOIBENINIII AGFOOEIJDHF, string DMLAAAJAFLL)
	{
		UnityEngine.Debug.Log("[AimBlendProbe] f=" + Time.frameCount + " uid=" + AGFOOEIJDHF.DECAHODEMEC + " " + DMLAAAJAFLL);
	}

	private static void NHADPLDNKPF(NOIBENINIII AGFOOEIJDHF, string DMLAAAJAFLL)
	{
		UnityEngine.Debug.LogWarning("[AimBlendProbe] f=" + Time.frameCount + " uid=" + AGFOOEIJDHF.DECAHODEMEC + " " + DMLAAAJAFLL);
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void MNBFIDGNJDC(NOIBENINIII AGFOOEIJDHF, string AFDNEEIIDHD, int DBCJOJGIAGB, AnimancerState DCNCKLOKFJM)
	{
		if (!KEKMGHHKDDM(AGFOOEIJDHF) || !(DCNCKLOKFJM is MixerState<Vector2> mixerState))
		{
			return;
		}
		string item = AGFOOEIJDHF.DECAHODEMEC + "/" + DBCJOJGIAGB + "/" + AFDNEEIIDHD;
		if (GNBFJMHJLJK.Add(item))
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			stringBuilder.Append("mixer.dump layer=").Append(DBCJOJGIAGB).Append(" tag=")
				.Append(AFDNEEIIDHD)
				.Append(" type=")
				.Append(DCNCKLOKFJM.GetType().Name)
				.Append(" children=");
			int childCount = mixerState.ChildCount;
			for (int i = 0; i < childCount; i++)
			{
				AnimancerState child = mixerState.GetChild(i);
				Vector2 threshold = mixerState.GetThreshold(i);
				stringBuilder.Append(i).Append(':').Append((child?.Clip != null) ? child.Clip.name : "null")
					.Append('@')
					.Append(JBJPFBMFINL(threshold))
					.Append("@x")
					.Append((child != null) ? child.Speed.ToString("F2") : "-")
					.Append((i + 1 < childCount) ? " " : string.Empty);
			}
			GNFCOGGNDKE(AGFOOEIJDHF, stringBuilder.ToString());
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void DCBEAOKJBOP(NOIBENINIII AGFOOEIJDHF, string MBBGBFIJHPA, Vector2 APOFOJPBCFG, string MOEHCGCAANA, bool JGLDDCFKFAJ)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			GNFCOGGNDKE(AGFOOEIJDHF, "pose.switch to=" + MBBGBFIJHPA + " moveDir=" + JBJPFBMFINL(APOFOJPBCFG) + " speedType=" + MOEHCGCAANA + " unavailable=" + (JGLDDCFKFAJ ? 1 : 0));
		}
	}

	private static string JBJPFBMFINL(Vector2 NECKPKCEBJM)
	{
		return "(" + NECKPKCEBJM.x.ToString("F2") + "," + NECKPKCEBJM.y.ToString("F2") + ")";
	}
}
