using UnityEngine;

namespace Lens.Gameplay.Story.Identity;

[DisallowMultipleComponent]
public class StoryObjectMarker : MonoBehaviour
{
	public long id;

	public string sourcePath;

	public bool isStub;
}
