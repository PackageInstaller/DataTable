public interface ISettingSave
{
	bool NeedSave();

	void CB_save();

	void CB_cancel();
}
