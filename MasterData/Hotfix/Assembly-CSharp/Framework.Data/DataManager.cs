using System.Collections.Generic;

namespace Framework.Data;

public interface DataManager
{
	void Load(string dataFile);

	void Reload();

	DataBase GetData(int key);

	void GetDataList(out object dataList);

	void GetKeyList(out List<int> keyList);

	int GetDataCount();
}
