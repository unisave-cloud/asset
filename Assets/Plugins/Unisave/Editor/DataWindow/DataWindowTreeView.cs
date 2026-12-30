// Modified for Unity 6.2+ generic trees. Unisave allocates integer row IDs locally.
using System.Collections.Generic;
using Unisave.Editor.DataWindow.TreeItems;
using Unisave.Facades;
using Unisave.Foundation;
using Unisave.Sessions;
using UnityEditor;
#if UNITY_6000_2_OR_NEWER
using TreeView = UnityEditor.IMGUI.Controls.TreeView<int>;
using TreeViewItem = UnityEditor.IMGUI.Controls.TreeViewItem<int>;
using TreeViewState = UnityEditor.IMGUI.Controls.TreeViewState<int>;
#else
using UnityEditor.IMGUI.Controls;
#endif

namespace Unisave.Editor.DataWindow
{
    class DataWindowTreeView : TreeView
    {
        public static TreeViewItem SelectedItem { get; private set; }

        public DataWindowTreeView(TreeViewState treeViewState) : base(treeViewState)
        {
            Reload();
        }
        
        protected override TreeViewItem BuildRoot()
        {
            var idAllocator = new IdAllocator();

            var root = new TreeViewItem {
                id = 0,
                depth = -1,
                displayName = "Root"
            };

            root.AddChild(new SessionIdItem(
                ClientFacade.ClientApp.Services.Resolve<ClientSessionIdRepository>(),
                idAllocator
            ));

            SetupDepthsFromParentsAndChildren(root);

            return root;
        }

        protected override void SelectionChanged(IList<int> selectedIds)
        {
            if (selectedIds.Count == 0 || selectedIds.Count > 1)
            {
                SelectedItem = null;
                return;
            }

            SelectedItem = FindItem(selectedIds[0], rootItem);
            
            switch (SelectedItem)
            {
                // ...
                
                default:
                    Selection.SetActiveObjectWithContext(null, null);
                    break;
            }
        }
    }
}
