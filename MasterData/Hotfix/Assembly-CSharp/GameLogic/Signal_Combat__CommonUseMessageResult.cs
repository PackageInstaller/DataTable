using System;

namespace GameLogic;

public delegate void Signal_Combat__CommonUseMessageResult(int msgType, int msgId, string msgStr, Action<bool> callback);
