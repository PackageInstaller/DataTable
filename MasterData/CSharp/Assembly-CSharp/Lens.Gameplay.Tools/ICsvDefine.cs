using System.Collections.Generic;

namespace Lens.Gameplay.Tools;

public interface ICsvDefine<T>
{
	T FromCsv(CsvDataRow row);

	List<string> ToCsv();
}
