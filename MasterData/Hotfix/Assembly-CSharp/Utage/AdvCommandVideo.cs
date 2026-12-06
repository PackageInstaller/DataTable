using CommonFrameWork;
using GF2.Message;
using UnityEngine;

namespace Utage;

internal class AdvCommandVideo : AdvCommand
{
	private bool isEndPlay = true;

	private CameraClearFlags cameraClearFlags;

	private Color cameraClearColor;

	private AssetFile file;

	private string label;

	private string target;

	private bool loop;

	private bool cancel;

	private string cameraName;

	public AdvCommandVideo(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		label = ParseCell<string>(AdvColumnName.Arg1);
		cameraName = ParseCell<string>(AdvColumnName.Arg2);
		loop = ParseCellOptional(AdvColumnName.Arg3, defaultVal: false);
		cancel = ParseCellOptional(AdvColumnName.Arg4, defaultVal: true);
	}

	public static bool ReplaceFileAppend(string fileName, out string replaceFile)
	{
		string empty = string.Empty;
		string newValue = ((Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 0) ? "_Male.usm" : "_Female.usm");
		empty = fileName.Replace(".usm", newValue);
		if (!string.IsNullOrEmpty(FFHMEDHDOCG.HJOCGHEADNO(empty)))
		{
			replaceFile = empty;
			return true;
		}
		if (!string.IsNullOrEmpty(FFHMEDHDOCG.HJOCGHEADNO(fileName)))
		{
			replaceFile = fileName;
			return true;
		}
		replaceFile = fileName;
		return false;
	}

	public override void DoCommand(AdvEngine engine)
	{
		if (uint.TryParse(label, out var result))
		{
			HPBAJLBFBOD dataById = LKPKEOCIFAI.AIMEMLGFKOF.GetDataById(result, ignoreEmpty: true);
			if (dataById != null)
			{
				if (Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 0)
				{
					target = dataById.OHOIEICOENB ?? "";
				}
				else
				{
					target = dataById.OOEEBGNFDPJ ?? "";
				}
				engine.GraphicManager.VideoManager.Play(target, cameraName, cancel);
				isEndPlay = false;
				NNHFCOKELMB nNHFCOKELMB = new NNHFCOKELMB
				{
					APJLCBGMDML = 3u,
					JAPGHBLFAKE = "gf2",
					MNPDHJCGDIC = result,
					BEKELALCFPO = target
				};
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.PlayAssetLog, null, nNHFCOKELMB);
				return;
			}
		}
		if (ReplaceFileAppend(label, out target))
		{
			engine.GraphicManager.VideoManager.Play(target, cameraName, cancel);
			isEndPlay = false;
		}
		else
		{
			isEndPlay = true;
		}
	}

	public override bool Wait(AdvEngine engine)
	{
		if (!isEndPlay)
		{
			isEndPlay = engine.GraphicManager.VideoManager.IsEndPlay(target);
			if (isEndPlay)
			{
				engine.GraphicManager.VideoManager.Complete(target);
				Camera componentInChildren = engine.EffectManager.FindTarget(AdvEffectManager.TargetType.Camera, cameraName).GetComponentInChildren<Camera>();
				cameraClearFlags = componentInChildren.clearFlags;
				cameraClearColor = componentInChildren.backgroundColor;
				componentInChildren.clearFlags = CameraClearFlags.Color;
				componentInChildren.backgroundColor = Color.black;
			}
			return true;
		}
		Camera componentInChildren2 = engine.EffectManager.FindTarget(AdvEffectManager.TargetType.Camera, cameraName).GetComponentInChildren<Camera>();
		componentInChildren2.clearFlags = cameraClearFlags;
		componentInChildren2.backgroundColor = cameraClearColor;
		if (Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<IONHDDLBOPP>() != null)
		{
			Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: false);
		}
		return false;
	}
}
