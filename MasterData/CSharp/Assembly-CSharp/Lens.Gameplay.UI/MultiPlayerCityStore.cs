using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Setting;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class MultiPlayerCityStore : BaseStore
{
	public void OnSyncData(int errorCode, SCRepeatEventLevelModify protoData)
	{
	}

	public void ReqOpenPageMultipleChange()
	{
		GameSettingManager.SetCustomValueInt(SettingType.OpenMultiPlayerCityGuide, 1);
		GameClientSetting gameClientSetting = ProtoFactory.Get<GameClientSetting>();
		GameClientSetting.SettingEntry settingEntry = ProtoFactory.Get<GameClientSetting.SettingEntry>();
		settingEntry.key = 100001.ToString();
		settingEntry.val = "1";
		gameClientSetting.entries.Add(settingEntry);
		NetManager.SendMessage(CSProtoIDType.CSProtoUpdateSetting, gameClientSetting);
	}

	public bool IsOpenPageMultipleChange()
	{
		return GameSettingManager.GetCustomValueInt(SettingType.OpenMultiPlayerCityGuide) == 1;
	}

	public override void Initialize()
	{
	}

	public override void Clear()
	{
	}
}
