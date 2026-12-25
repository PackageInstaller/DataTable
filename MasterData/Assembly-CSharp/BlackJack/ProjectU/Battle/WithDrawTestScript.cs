using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.Battle;

public class WithDrawTestScript : MonoBehaviour
{
	public Image targetImage;

	public void CaptureSnapShot(int p1)
	{
		MonoSingleton<WithDrawSnapShotLocalDataManager>.Instance.CreateSnapShot(p1);
	}

	public void ReadSnapShot(int p1)
	{
		WithDrawSnapShot withDrawSnapShot = MonoSingleton<WithDrawSnapShotLocalDataManager>.Instance.Read(p1);
		targetImage.sprite = Sprite.Create(withDrawSnapShot.GetScreenShotTexture(), new Rect(0f, 0f, withDrawSnapShot.ScreenShotWidth, withDrawSnapShot.ScreenShotHeight), new Vector2(0.5f, 0.5f));
	}

	public void Delete(int p1)
	{
		MonoSingleton<WithDrawSnapShotLocalDataManager>.Instance.Delete(p1);
	}

	public void DeleteAll()
	{
		MonoSingleton<WithDrawSnapShotLocalDataManager>.Instance.DeleteAll();
	}
}
