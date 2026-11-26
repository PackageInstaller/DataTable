using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ActivityData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "sign")]
	public Sign sign { get; set; }

	[ProtoMember(2, Name = "stamina_box_up")]
	public StaminaBoxUp staminaBoxUp { get; set; }

	[ProtoMember(3, Name = "daily_sign")]
	public DailySign dailySign { get; set; }

	[ProtoMember(4, Name = "daily_task")]
	public DailyTask dailyTask { get; set; }

	[ProtoMember(5, Name = "act_kibo_duel")]
	public ActKiBoDuel actKiboDuel { get; set; }

	[ProtoMember(6, Name = "submit_item_task")]
	public SubmitItemTask submitItemTask { get; set; }

	[ProtoMember(7, Name = "double_drop")]
	public DoubleDrop doubleDrop { get; set; }

	[ProtoMember(8, Name = "popper_party")]
	public PopperParty popperParty { get; set; }

	[ProtoMember(9, Name = "tour_group")]
	public KiboTourGroup tourGroup { get; set; }

	[ProtoMember(10, Name = "jade_web_game")]
	public PlayerJadeGameData jadeWebGame { get; set; }

	[ProtoMember(11, Name = "grow_up")]
	public GrowUp growUp { get; set; }

	[ProtoMember(12, Name = "kibo_survey")]
	public KiboSurvey kiboSurvey { get; set; }

	[ProtoMember(13, Name = "version_sign")]
	public VersionSign versionSign { get; set; }

	[ProtoMember(14, Name = "activity_follow")]
	public ActFollow activityFollow { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (sign != null)
		{
			ProtoFactory.Recycle(sign);
			sign = null;
		}
		if (staminaBoxUp != null)
		{
			ProtoFactory.Recycle(staminaBoxUp);
			staminaBoxUp = null;
		}
		if (dailySign != null)
		{
			ProtoFactory.Recycle(dailySign);
			dailySign = null;
		}
		if (dailyTask != null)
		{
			ProtoFactory.Recycle(dailyTask);
			dailyTask = null;
		}
		if (actKiboDuel != null)
		{
			ProtoFactory.Recycle(actKiboDuel);
			actKiboDuel = null;
		}
		if (submitItemTask != null)
		{
			ProtoFactory.Recycle(submitItemTask);
			submitItemTask = null;
		}
		if (doubleDrop != null)
		{
			ProtoFactory.Recycle(doubleDrop);
			doubleDrop = null;
		}
		if (popperParty != null)
		{
			ProtoFactory.Recycle(popperParty);
			popperParty = null;
		}
		if (tourGroup != null)
		{
			ProtoFactory.Recycle(tourGroup);
			tourGroup = null;
		}
		if (jadeWebGame != null)
		{
			ProtoFactory.Recycle(jadeWebGame);
			jadeWebGame = null;
		}
		if (growUp != null)
		{
			ProtoFactory.Recycle(growUp);
			growUp = null;
		}
		if (kiboSurvey != null)
		{
			ProtoFactory.Recycle(kiboSurvey);
			kiboSurvey = null;
		}
		if (versionSign != null)
		{
			ProtoFactory.Recycle(versionSign);
			versionSign = null;
		}
		if (activityFollow != null)
		{
			ProtoFactory.Recycle(activityFollow);
			activityFollow = null;
		}
	}
}
