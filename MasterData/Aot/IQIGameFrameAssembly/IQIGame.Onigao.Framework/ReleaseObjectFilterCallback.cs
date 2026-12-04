using System.Collections.Generic;

namespace IQIGame.Onigao.Framework;

public delegate List<T> ReleaseObjectFilterCallback<T>(List<T> candidateObjects, int toReleaseCount, float expireTime) where T : IPoolObject;
