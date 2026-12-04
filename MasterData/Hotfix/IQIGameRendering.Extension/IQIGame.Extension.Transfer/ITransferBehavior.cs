namespace IQIGame.Extension.Transfer;

public interface ITransferBehavior
{
	bool HasProperty(TransferMixKey key);

	void SetProperty(TransferMixKey key, TransferMixValue value);

	TransferMixValue GetProperty(TransferMixKey key);

	TransferRecordedValue RecordProperty(TransferMixKey key);

	void RestoreProperty(TransferMixKey key, TransferRecordedValue record);
}
