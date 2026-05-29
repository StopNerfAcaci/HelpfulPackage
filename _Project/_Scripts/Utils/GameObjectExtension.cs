using UnityEngine;

namespace Utils.Extensions
{
    public static class GameObjectExtension
    {
        public static T GetOrAddComponent<T>(this GameObject self)
            where T : Component
        {
            if (self.TryGetComponent<T>(out var component) == false)
            {
                component = self.AddComponent<T>();
            }

            return component;
        }

        public static T GetOrAddComponent<T>(this Component self)
            where T : Component
        {
            if (self.TryGetComponent<T>(out var component) == false)
            {
                component = self.gameObject.AddComponent<T>();
            }

            return component;
        }
        public static T SetActive<T>(this T self) where T : MonoBehaviour
        {
            self.gameObject.SetActive(true);
            return self;
        }

        public static T SetInactive<T>(this T self) where T : MonoBehaviour
        {
            self.gameObject.SetActive(false);
            return self;
        }

        public static T SetActive<T>(this T self, bool active) where T : MonoBehaviour
        {
            self.gameObject.SetActive(active);
            return self;
        }
    }
}