using System.Collections.Generic;
using Entitas;

namespace CSnap.Client;

public interface IGMCommandHandler
{
	bool HandleCommand(Entity entity, string commandName, ref List<string> paramList);
}
