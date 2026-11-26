using System.Collections.Generic;

namespace LuaReload;

public interface IInternal
{
	bool IsLuaStarted();

	void Inject();

	void ToReload(string tableName, string funcName, string luaFolder, List<string> modifys, string luaVersion);
}
