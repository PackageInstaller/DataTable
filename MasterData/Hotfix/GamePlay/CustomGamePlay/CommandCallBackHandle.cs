namespace CustomGamePlay;

public delegate void CommandCallBackHandle(CommandID commandID, uint actorSelf, uint actorSend, PassiveCommandArgs? args);
