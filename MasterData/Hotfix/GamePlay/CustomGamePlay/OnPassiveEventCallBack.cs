namespace CustomGamePlay;

public delegate void OnPassiveEventCallBack(CommandID _operationID, PassiveSkillBase _skill, uint _ownerID, uint senderID, PassiveCommandArgs? args);
