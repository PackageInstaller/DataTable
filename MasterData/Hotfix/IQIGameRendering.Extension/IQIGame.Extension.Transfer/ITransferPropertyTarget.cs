namespace IQIGame.Extension.Transfer;

public interface ITransferPropertyTarget
{
	bool HasTransferProperty(TransferMixKey key);

	TransferMixValue GetTransferProperty(TransferMixKey key);

	void SetTransferProperty(TransferMixKey key, TransferMixValue value);
}
