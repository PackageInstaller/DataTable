using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffAvatar : DCombatBuff
{
	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		int avatar = _buffData.intParam[0];
		if (!(_core == null) && _core.Self != null && !(_core.Self.BindChar == null))
		{
			_core.Self.SetAvatar(avatar);
			ModelAvatar activeAvatar = _core.Self.BindChar.GetActiveAvatar();
			if (activeAvatar != null && activeAvatar.Model != null)
			{
				activeAvatar.Model.enabled = false;
				activeAvatar.Model.PlayStageAction(activeAvatar.ModelData.stageAction);
				Singleton<SignalManager>.Get().Find<Signal_Combat__ChangeAvatar>()?.Invoke(_core.Self);
			}
		}
	}

	public override void Cancel()
	{
		if (!(_core == null) && _core.Self != null && !(_core.Self.BindChar == null))
		{
			_core.Self.SetAvatar(_buffData.intParam[1]);
			Singleton<SignalManager>.Get().Find<Signal_Combat__ChangeAvatar>()?.Invoke(_core.Self);
		}
	}
}
