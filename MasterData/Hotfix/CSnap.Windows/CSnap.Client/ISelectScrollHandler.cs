namespace CSnap.Client;

public interface ISelectScrollHandler
{
	void SetSelect(int value);

	bool CheckIsSelect(int value);

	bool CheckSelect(int value);
}
