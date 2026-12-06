using CommonFrameWork;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[HideInMenu]
[CustomStyle("Audio")]
[JDLGJJPAOKN(typeof(NormalActionTrack))]
public class AudioTask : NormalTaskBase
{
	public enum IFJBAPEJFMG
	{
		None,
		Normal,
		Sex
	}

	public IFJBAPEJFMG Type = IFJBAPEJFMG.Normal;

	public int Audioid;

	public int MaleAudioId;

	public int FemaleAudioId;

	private bool NMFGEDKGELO(out int CFOJAGIBLJB)
	{
		CFOJAGIBLJB = 0;
		bool result = false;
		switch (Type)
		{
		case IFJBAPEJFMG.None:
			NKPCJIMOOLG.NHADPLDNKPF("存在未配置的音频任务配置！ 配置文件：" + name);
			break;
		case IFJBAPEJFMG.Normal:
			result = true;
			CFOJAGIBLJB = Audioid;
			break;
		case IFJBAPEJFMG.Sex:
			switch (Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH())
			{
			case CKAPHICAFCE.Male:
				result = true;
				CFOJAGIBLJB = MaleAudioId;
				break;
			case CKAPHICAFCE.Female:
				result = true;
				CFOJAGIBLJB = FemaleAudioId;
				break;
			}
			break;
		default:
			NKPCJIMOOLG.HCACLDKOOCC($"音频任务配置中存在不支持的类型（{Type}）! ");
			break;
		}
		return result;
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		IsCompleted = true;
		if (NMFGEDKGELO(out var CFOJAGIBLJB))
		{
			CGBMGEDJEOK.GIHGGCIHBLK(CFOJAGIBLJB);
		}
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
	}
}
