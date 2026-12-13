using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.Battle;

public class WithDrawTestScript : MonoBehaviour
{
	public Image targetImage;

	public void CaptureSnapShot(int _1)
	{
		MonoSingleton<WithDrawSnapShotLocalDataManager>.Instance.CreateSnapShot(_1);
	}

	public void ReadSnapShot(int _1)
	{
		WithDrawSnapShot withDrawSnapShot = MonoSingleton<WithDrawSnapShotLocalDataManager>.Instance.Read(_1);
		targetImage.sprite = Sprite.Create(withDrawSnapShot.GetScreenShotTexture(), new Rect(0f, 0f, withDrawSnapShot.ScreenShotWidth, withDrawSnapShot.ScreenShotHeight), new Vector2(0.5f, 0.5f));
	}

	public void Delete(int _1)
	{
		MonoSingleton<WithDrawSnapShotLocalDataManager>.Instance.Delete(_1);
	}

	public void DeleteAll()
	{
		MonoSingleton<WithDrawSnapShotLocalDataManager>.Instance.DeleteAll();
	}
}
