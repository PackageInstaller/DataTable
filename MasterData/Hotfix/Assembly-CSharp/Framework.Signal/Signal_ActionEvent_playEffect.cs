namespace Framework.Signal;

public delegate void Signal_ActionEvent_playEffect(ActionData in_data, string in_effectName, string in_aliasName, EnumEffectBindPoint in_bindPoint, EnumEffectEndCondition in_endType, bool in_followPos, bool in_followRot, string in_unlockLimit, bool in_actionEndStopFollow, bool in_onlyPlayerCanPlay, bool in_supporterSetLayer);
