// Modified for Unity 6.2+ generic trees. Unisave allocates integer row IDs locally.
using Unisave.Sessions;
using UnityEditor;
#if UNITY_6000_2_OR_NEWER
using TreeViewItem = UnityEditor.IMGUI.Controls.TreeViewItem<int>;
#else
using UnityEditor.IMGUI.Controls;
#endif
using UnityEngine;

namespace Unisave.Editor.DataWindow.TreeItems
{
    public sealed class SessionIdItem : TreeViewItem
    {
        public ClientSessionIdRepository Repository { get; }
        private readonly IdAllocator idAllocator;
        
        public SessionIdItem(
            ClientSessionIdRepository repository,
            IdAllocator idAllocator
        )
        {
            this.Repository = repository;
            this.idAllocator = idAllocator;

            string sessionId = Repository.GetSessionId() ?? "null";
            
            id = idAllocator.NextId();
            displayName = "Session ID [" + sessionId + "]";
            icon = (Texture2D)EditorGUIUtility.IconContent(
                "CloudConnect"
            ).image;
        }
    }
}