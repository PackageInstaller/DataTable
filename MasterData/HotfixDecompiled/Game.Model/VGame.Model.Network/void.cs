namespace VGame.Model.Network
{
	public delegate void OnZoneDisConnect(Reconnector reconnector, GCloudConnection conn, Action<int> zoneCallback, bool notrc = false);
}
