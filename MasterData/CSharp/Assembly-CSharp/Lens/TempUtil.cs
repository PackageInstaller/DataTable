using System.IO;

namespace Lens;

public class TempUtil
{
	public static string OptimizePath(string path)
	{
		string result = path;
		if (path.Contains(':'))
		{
			result = Path.GetRelativePath(Directory.GetCurrentDirectory(), path);
		}
		return result;
	}
}
