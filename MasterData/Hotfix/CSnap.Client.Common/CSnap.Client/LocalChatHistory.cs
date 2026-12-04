using System;
using System.Collections.Generic;

namespace CSnap.Client;

[Serializable]
public class LocalChatHistory
{
	public Dictionary<uint, int> userData;
}
