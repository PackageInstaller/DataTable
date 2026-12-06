using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

public class PlayPlayableClip : PlayableAsset, ITimelineClipAsset
{
	public bool UseCommanderAnim;

	public bool UseCustomAnimPath;

	public string FormatAnimClipName = string.Empty;

	public string CommanderAnimClipName = string.Empty;

	public string CustomAnimClipPath = string.Empty;

	public bool IsMuteVFX;

	public int ActorId;

	public static readonly string[] Lobby_Stuffs = new string[2] { "Control", "Lobby" };

	public ClipCaps clipCaps => ClipCaps.ClipIn | ClipCaps.SpeedMultiplier;

	private bool IsDorm
	{
		get
		{
			if (!string.IsNullOrEmpty(FormatAnimClipName))
			{
				if (!FormatAnimClipName.Contains("Bedroom") && !FormatAnimClipName.EndsWith("Cloth_After") && !FormatAnimClipName.EndsWith("Cloth_Before"))
				{
					return FormatAnimClipName.EndsWith("_Cloth_Idle");
				}
				return true;
			}
			return false;
		}
	}

	private bool IsLobby
	{
		get
		{
			if (!string.IsNullOrEmpty(FormatAnimClipName))
			{
				return Lobby_Stuffs.Any((string ILNNHDBMNMF) => FormatAnimClipName.Contains(ILNNHDBMNMF));
			}
			return false;
		}
	}

	public override double duration => 100.0;

	private void AEHFJILNFFC()
	{
	}

	private ValueDropdownList<string> LDNIBPHBMOG()
	{
		ValueDropdownList<string> valueDropdownList = new ValueDropdownList<string>
		{
			{ "整备室-[入场]", "c_{0}_BarrackEntrance_Normal" },
			{ "整备室-[Idle]", "c_{0}_BarrackIdle" }
		};
		LKPKEOCIFAI.GCOIBHGFMOC();
		LKPKEOCIFAI.LBMFBKMKOMM(FFHMEDHDOCG.DDEILPGDLMM(), FAIPBHIEHGC: true);
		HashSet<string> hashSet = new HashSet<string>();
		foreach (EMPGCFDEPAD item in LKPKEOCIFAI.NEPDOPMNJAI.GetList())
		{
			hashSet.Add(item.GCMLKHLELJG);
		}
		foreach (LNBJJEKLKHM item2 in LKPKEOCIFAI.NFCAJAPGDIF.GetList())
		{
			hashSet.Add(item2.LPGLJLFKGKP);
		}
		foreach (ABCANGECAIN item3 in LKPKEOCIFAI.GHDKCLFJLPN.GetList())
		{
			hashSet.Add(item3.GCMLKHLELJG);
		}
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (OOEDOMCFFAM item4 in LKPKEOCIFAI.CJPJOENAHLN.GetList())
		{
			string[] lobby_Stuffs = Lobby_Stuffs;
			foreach (string text in lobby_Stuffs)
			{
				string text2 = FFHMEDHDOCG.BPEHGDCOJGL(item4.HACANAMJBIG);
				string path = "Assets/ArtsResource/Player/" + text2 + "/" + item4.HACANAMJBIG + text;
				if (!Directory.Exists(path))
				{
					continue;
				}
				string[] files = Directory.GetFiles(path, "*.anim", SearchOption.TopDirectoryOnly);
				for (int j = 0; j < files.Length; j++)
				{
					string fileName = Path.GetFileName(files[j]);
					if (fileName.Contains(item4.HACANAMJBIG))
					{
						string text3 = fileName.Replace(item4.HACANAMJBIG, "{0}");
						text3 = text3.Replace(".anim", "");
						hashSet.Add(text3);
						hashSet2.Add(text3);
					}
				}
			}
		}
		foreach (string item5 in hashSet)
		{
			valueDropdownList.Add(item5);
		}
		valueDropdownList.Add("c_{0}_Cloth_After");
		valueDropdownList.Add("c_{0}_Cloth_Before");
		valueDropdownList.Add("c_{0}_Cloth_Idle");
		return valueDropdownList;
	}

	private void HJDJGIKNFHD()
	{
		if (IsDorm)
		{
			AEHFJILNFFC();
		}
		else if (IsLobby)
		{
			HIOCBHNHBNL();
		}
		else if (!UseCommanderAnim)
		{
			CBDDODMKLHN();
		}
	}

	private void DHANINHBEED()
	{
		if (UseCommanderAnim)
		{
			OBOEGNIDONP();
		}
	}

	private void CBDDODMKLHN()
	{
	}

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		ODOLFDHCABB template = new ODOLFDHCABB
		{
			DLJMNOFADCJ = UseCommanderAnim,
			GHBMKFEGKHB = FormatAnimClipName,
			BAFOEPPJJFH = CommanderAnimClipName,
			PKPMHNIJLGG = UseCustomAnimPath,
			LOLPLIPAJKL = CustomAnimClipPath,
			CLPGONPNHKP = IsMuteVFX,
			NHGCACJKGEC = ActorId,
			LMMAHNBNLCA = IsDorm,
			PGNKHAHKBGE = IsLobby
		};
		return ScriptPlayable<ODOLFDHCABB>.Create(AGPJGJBJACB, template);
	}

	private void GAFILCIHGHG()
	{
	}

	private void LIJHFJJMAFF()
	{
	}

	private void DGMNHABEDMK()
	{
		if (UseCustomAnimPath)
		{
			LIJHFJJMAFF();
		}
	}

	private void OBOEGNIDONP()
	{
	}

	private void HIOCBHNHBNL()
	{
	}

	private ValueDropdownList<string> KCNDOOBDCDH()
	{
		ValueDropdownList<string> valueDropdownList = new ValueDropdownList<string>();
		string text = "Assets/ArtsResource/Commander";
		if (!Directory.Exists(text))
		{
			return valueDropdownList;
		}
		string[] files = Directory.GetFiles(text, "*.anim", SearchOption.AllDirectories);
		for (int i = 0; i < files.Length; i++)
		{
			string text2 = files[i].Replace("\\", "/").Replace(text + "/", "").Replace(".anim", "");
			valueDropdownList.Add(text2, text2);
		}
		return valueDropdownList;
	}

	[CompilerGenerated]
	private bool LOFFCNLMGJN(string ILNNHDBMNMF)
	{
		return FormatAnimClipName.Contains(ILNNHDBMNMF);
	}
}
