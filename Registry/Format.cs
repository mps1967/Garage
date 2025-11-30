using System;
using System.Collections.Generic;
using System.Text;

namespace Registry
{
    // public  class Format
    /*
     * Every file in the registry is a catalog. Its format is described 
     * by its blueprint.
     * The blueprint is a catalog registered with the registry.
     * Regular catalogs with a blueprint have the constraint that their 
     * keys must be keys in the blueprint.
     * The value for each key must have the format described in the 
     * blueprint for the respective key.
     * The restriction that the key must be key in the blueprint is enough 
     * to not put restrictions on the kormat of the keys.
     * Keys not found in the blueprint are considered to be caused by changes 
     * in the blueprint and are ignored.
     * The value restrictions in the blueprint can be the following @, @int, 
     * @float, @@BP2:
     *  * A value not starting with @ in the bluepront allows any string in 
     *  the catalog and can be used for other application purposes if necessary.
     *  
     *  * @ = non-empty string.
     *  * @int: an int is expected.
     *  * @float: a float is expected.
     *  * @ConsoleColor 
     *  * @bool
     *  * @@BP2: the value must be the name of a file in the directory BP2 
     *      that should respect BP2.
     *  
     *  * Each Blueprint corresponds to a file in the Application data 
     *      directory.
     *  * The blueprints are growing and can be also edited with the separate 
     *      CatalogManager application.
     *  
     *  For BrandModel and VehicleTypes blueprints the values are used for 
     *      pre-populating the VehicleProperties.
    */

//    {
//        public Format()
 //   }
}
