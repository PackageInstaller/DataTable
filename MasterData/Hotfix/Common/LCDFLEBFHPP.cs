using System.Collections.Generic;

public readonly struct LCDFLEBFHPP
{
	public readonly List<uint> PPGIAPCPFCP = new List<uint>();

	public readonly PBJEEHCPPDJ PBJEEHCPPDJ;

	public readonly AFPCDFBNIMF AFPCDFBNIMF;

	public readonly ILMNBOKEIIO ILMNBOKEIIO;

	public readonly uint CBECDDGNJBP;

	public LCDFLEBFHPP(List<uint> GAPOKEMFKGJ, PBJEEHCPPDJ DBNKCAMMDJL, AFPCDFBNIMF DAGPFEIIKHD, ILMNBOKEIIO PJDNEPAIFHK, uint KNAMEIBOJNI)
	{
		foreach (uint item in GAPOKEMFKGJ)
		{
			PPGIAPCPFCP.Add(item);
		}
		PBJEEHCPPDJ = DBNKCAMMDJL;
		AFPCDFBNIMF = DAGPFEIIKHD;
		ILMNBOKEIIO = PJDNEPAIFHK;
		CBECDDGNJBP = KNAMEIBOJNI;
	}

	public override string ToString()
	{
		return $"格子:{PPGIAPCPFCP.ToString()}  区域类型:{PBJEEHCPPDJ}  区域属性:{AFPCDFBNIMF}  来源:{ILMNBOKEIIO} 触发事件id：{CBECDDGNJBP}";
	}
}
