namespace Azur.Gameplay.Core;

public interface IVarList
{
	int count { get; }

	IVarList Clone();

	VarType GetVarType(int index);

	Var GetVar(int index);

	bool GetBool(int index);

	int GetInt(int index);

	long GetLong(int index);

	float GetFloat(int index);

	double GetDouble(int index);

	string GetString(int index);

	byte[] GetBinary(int index);
}
