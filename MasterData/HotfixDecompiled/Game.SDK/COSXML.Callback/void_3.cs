namespace COSXML.Callback
{
	public delegate void OnSuccessCallback<T>(T cosResult) where T : CosResult;
}
