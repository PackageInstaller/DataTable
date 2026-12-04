namespace CustomGamePlay;

public class OnCreateBulletArgs : PassiveCommandArgs
{
	public int CreateBulletID;

	public OnCreateBulletArgs()
	{
		OwnerCommandID = CommandID.ECreateBullet;
	}

	public void Init(int bulletId)
	{
		CreateBulletID = bulletId;
	}

	public override void OnReset()
	{
		base.OnReset();
		CreateBulletID = 0;
	}
}
