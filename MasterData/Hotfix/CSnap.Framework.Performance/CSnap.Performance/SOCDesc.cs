using System.Text.RegularExpressions;

namespace CSnap.Performance;

public class SOCDesc
{
	public string socLowerName;

	public SOCBrand socBrand;

	public string gpuLowerName;

	public GPUBrand gpuBrand;

	public bool isPowerVR;

	public SOCDesc(string socName, string gpuName)
	{
		socLowerName = socName.ToLowerInvariant();
		if (socLowerName.StartsWith("apq") || socLowerName.StartsWith("msm") || socLowerName.StartsWith("qm") || socLowerName.StartsWith("sdm") || socLowerName.StartsWith("sm") || socLowerName.Contains("qualcomm") || gpuName.Contains("Adreno"))
		{
			socBrand = SOCBrand.QUALCOMM;
		}
		else if (socLowerName.StartsWith("mt") || socName.Contains("MT"))
		{
			socBrand = SOCBrand.MTK;
		}
		else if (socLowerName.Contains("exynos") || socLowerName.Contains("universal"))
		{
			socBrand = SOCBrand.SUMSUNG;
		}
		else if (socLowerName.StartsWith("apple"))
		{
			socBrand = SOCBrand.APPLE;
		}
		else if (IsUniSOC(socName))
		{
			socBrand = SOCBrand.UNISOC;
		}
		gpuLowerName = gpuName.ToLowerInvariant();
		isPowerVR = gpuLowerName.Contains("powervr");
	}

	private static bool IsUniSOC(string soc)
	{
		soc = soc.Trim();
		string text = soc.ToLowerInvariant();
		if (text.Contains("unisoc") || text.Contains("spreadtrum") || text.Contains("sp") || text.Contains("ums"))
		{
			return true;
		}
		string pattern = "^T\\d+$";
		if (Regex.IsMatch(soc, pattern))
		{
			return true;
		}
		pattern = "^ud\\d+$";
		if (Regex.IsMatch(text, pattern))
		{
			return true;
		}
		return false;
	}
}
