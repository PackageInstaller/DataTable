using UnityEngine;
using UnityEngine.Playables;

public class TimelineTest : MonoBehaviour
{
	public GameObject mTarget;

	public GameObject mPrefab;

	private Camera mCamera;

	public GameObject mSkill;

	private PlayableDirector mDirector;

	private PlayableDirector mDirectorSkill;

	private bool mbPlaying;

	private void Awake()
	{
		GameObject gameObject = Object.Instantiate(mPrefab);
		mDirector = gameObject.GetComponent<PlayableDirector>();
		gameObject.transform.position = mTarget.transform.position;
		gameObject.transform.rotation = mTarget.transform.rotation;
		mCamera = gameObject.GetComponentInChildren<Camera>();
		mCamera.enabled = false;
		GameObject gameObject2 = Object.Instantiate(mSkill);
		mDirectorSkill = gameObject2.GetComponent<PlayableDirector>();
	}

	private void Update()
	{
		if (mbPlaying && mDirector.state != PlayState.Playing)
		{
			mCamera.enabled = false;
			Object.Instantiate(mSkill).GetComponent<PlayableDirector>().Play();
			mbPlaying = false;
		}
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(20f, 20f, 100f, 40f), "Play1"))
		{
			mDirector.Play();
			Camera.main.enabled = false;
			mCamera.enabled = true;
			mbPlaying = true;
		}
		if (GUI.Button(new Rect(20f, 80f, 100f, 40f), "Play2"))
		{
			mCamera.enabled = false;
			Object.Instantiate(mSkill).GetComponent<PlayableDirector>().Play();
		}
	}
}
